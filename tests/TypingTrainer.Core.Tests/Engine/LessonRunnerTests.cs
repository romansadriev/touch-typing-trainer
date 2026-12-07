using TypingTrainer.Core.Content;
using TypingTrainer.Core.Engine;

namespace TypingTrainer.Core.Tests.Engine;

public class LessonRunnerTests
{
    private static Lesson MakeLesson() => new()
    {
        Number = 1,
        Title = "Тестовый урок",
        Goal = "Проверка стейт-машины",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.Cryptogram, "а", ["ол", "ов"]),
            new ExerciseUnit(ExerciseKind.WordDrill, "е", ["вол", "лов"]), // последний пункт — зацикливается
        ],
    };

    private static ErrorTable MakeErrorTable() =>
        new([new ErrorTableEntry('о', 'л', "олол")]);

    private static void TypeCorrectly(LessonRunner runner, ref long tick)
    {
        var line = runner.CurrentLineText;
        foreach (var expected in line)
        {
            runner.RecordKeystroke(expected, tick++);
        }
    }

    [Fact]
    public void Constructor_StartsOnFirstPlannedLine()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable());

        Assert.Equal("ол", runner.CurrentLineText);
        Assert.False(runner.IsInCorrectionMode);
        Assert.Equal(0, runner.CurrentPosition);
    }

    [Fact]
    public void TypingAllLinesCorrectly_AdvancesThroughPlannedLines_ThenLoopsLastUnit()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable());
        long tick = 0;

        TypeCorrectly(runner, ref tick);
        Assert.Equal("ов", runner.CurrentLineText); // первый пункт пройден без ошибок

        TypeCorrectly(runner, ref tick);
        Assert.Equal("вол", runner.CurrentLineText); // плановые строки закончились -> последний пункт

        TypeCorrectly(runner, ref tick);
        Assert.Equal("лов", runner.CurrentLineText);

        TypeCorrectly(runner, ref tick);
        Assert.Equal("вол", runner.CurrentLineText); // зациклилось на начало последнего пункта

        TypeCorrectly(runner, ref tick);
        Assert.Equal("лов", runner.CurrentLineText);
    }

    [Fact]
    public void MistakeWithKnownPair_InsertsCorrectiveCryptogramFromErrorTable_BeforeNextPlannedLine()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable());
        long tick = 0;

        // Строка "ол": печатаем 'л' вместо 'о' (перепутали пару о-л, она есть в таблице ошибок).
        // Неверный символ не печатается, поэтому дальше нужно нажать правильное 'о' и затем 'л'.
        runner.RecordKeystroke('л', tick++);
        runner.RecordKeystroke('о', tick++);
        runner.RecordKeystroke('л', tick++);

        Assert.Equal("олол", runner.CurrentLineText);
        Assert.True(runner.IsInCorrectionMode);

        TypeCorrectly(runner, ref tick);

        // После отработки ошибки — возвращаемся к плановым строкам, а не повторяем упражнение.
        Assert.Equal("ов", runner.CurrentLineText);
        Assert.False(runner.IsInCorrectionMode);
    }

    [Fact]
    public void MistakeWithUnknownPair_DoesNotInsertCorrection()
    {
        var lesson = new Lesson
        {
            Number = 1,
            Title = "Тест",
            Goal = "Тест",
            Exercises = [new ExerciseUnit(ExerciseKind.Cryptogram, "а", ["аб"])],
        };
        var runner = new LessonRunner(lesson, MakeErrorTable()); // в таблице только о-л
        long tick = 0;

        runner.RecordKeystroke('я', tick++); // опечатка, но пары "а-я" в таблице нет
        runner.RecordKeystroke('а', tick++); // неверный символ не принят — набираем правильный
        runner.RecordKeystroke('б', tick++);

        // Раз лесson содержит только один ExerciseUnit из одной строки, после её завершения
        // зацикливается он же (это и плановые, и "последний пункт" одновременно).
        Assert.Equal("аб", runner.CurrentLineText);
        Assert.False(runner.IsInCorrectionMode);
    }

    [Fact]
    public void CorrectionMode_DoesNotRecursivelyQueueMoreCorrections()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable());
        long tick = 0;

        runner.RecordKeystroke('л', tick++); // ошибка о->л
        runner.RecordKeystroke('о', tick++);
        runner.RecordKeystroke('л', tick++);
        Assert.Equal("олол", runner.CurrentLineText);
        Assert.True(runner.IsInCorrectionMode);

        // Печатаем корректирующую криптограмму тоже с ошибкой (о->л) — не должно зациклить
        // бесконечную очередь коррекций.
        foreach (var expected in runner.CurrentLineText)
        {
            if (expected == 'о')
            {
                runner.RecordKeystroke('л', tick++); // ошибка: символ не принят
            }

            runner.RecordKeystroke(expected, tick++);
        }

        Assert.Equal("ов", runner.CurrentLineText);
        Assert.False(runner.IsInCorrectionMode);
    }

    [Fact]
    public void TypingAllLinesCorrectly_WithRepeatFinalExerciseDisabled_EndsInsteadOfLooping()
    {
        // Экзамен использует этот флаг, чтобы фиксированный текст не зацикливался (см.
        // ExamViewModel) — в отличие от урока (см. тест выше), где зацикливание намеренное.
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable(), repeatFinalExercise: false);
        long tick = 0;

        TypeCorrectly(runner, ref tick); // "ол" -> "ов"
        Assert.Equal("ов", runner.CurrentLineText);

        TypeCorrectly(runner, ref tick); // "ов" -> "вол" (последний пункт, первая строка)
        Assert.Equal("вол", runner.CurrentLineText);

        TypeCorrectly(runner, ref tick); // "вол" -> "лов" (последний пункт, вторая/последняя строка)
        Assert.Equal("лов", runner.CurrentLineText);

        TypeCorrectly(runner, ref tick); // план исчерпан, повтора нет -> пусто, а не снова "вол"
        Assert.False(runner.HasContent);
        Assert.Equal(string.Empty, runner.CurrentLineText);
    }

    [Fact]
    public void WrongKey_IsCountedButDoesNotAdvanceCursor()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable()); // первая строка — "ол"
        long tick = 0;

        runner.RecordKeystroke('л', tick++); // вместо 'о'

        // Символ не напечатан: курсор на месте, строка та же, ждём правильную клавишу.
        Assert.Equal(0, runner.CurrentPosition);
        Assert.Equal("ол", runner.CurrentLineText);
        Assert.True(runner.IsAwaitingCorrectKey);

        // При этом ошибка засчитана в метрики — "не напечаталось" не значит "не было".
        Assert.Equal(1, runner.CurrentLineSession.TotalKeystrokes);
        Assert.Equal(1, runner.CurrentLineSession.IncorrectKeystrokes);
    }

    [Fact]
    public void CorrectKeyAfterWrongOne_AdvancesAndKeepsPositionMarkedAsMistaken()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable()); // "ол"
        long tick = 0;

        runner.RecordKeystroke('л', tick++); // ошибка на позиции 0
        runner.RecordKeystroke('о', tick++); // правильная клавиша — идём дальше

        Assert.Equal(1, runner.CurrentPosition);
        Assert.False(runner.IsAwaitingCorrectKey);

        // Позиция остаётся помеченной: учащийся должен видеть, где именно споткнулся.
        Assert.True(runner.WasMistakenAt(0));
        Assert.False(runner.WasMistakenAt(1));
    }

    [Fact]
    public void NewLine_ResetsMistakeMarksAndAwaitingState()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable()); // "ол" -> "ов"
        long tick = 0;

        runner.RecordKeystroke('в', tick++); // ошибка на позиции 0
        runner.RecordKeystroke('о', tick++);
        runner.RecordKeystroke('л', tick++); // строка дописана

        Assert.Equal("ов", runner.CurrentLineText);
        Assert.False(runner.IsAwaitingCorrectKey);
        Assert.False(runner.WasMistakenAt(0));
        Assert.Equal(0, runner.CurrentLineSession.TotalKeystrokes);
    }

    [Fact]
    public void RepeatedMistakesOnSamePair_InOneLine_InsertOnlyOneCorrectiveCryptogram()
    {
        // Строка "вол": путаем о->л дважды подряд. По методике коррекция даётся на ПАРУ клавиш,
        // поэтому криптограмма должна быть одна, а не по одной на каждое ошибочное нажатие.
        var lesson = new Lesson
        {
            Number = 1,
            Title = "Тест",
            Goal = "Тест",
            Exercises = [new ExerciseUnit(ExerciseKind.WordDrill, "а", ["оо", "ов"])],
        };
        var runner = new LessonRunner(lesson, MakeErrorTable());
        long tick = 0;

        runner.RecordKeystroke('л', tick++); // ошибка о->л
        runner.RecordKeystroke('о', tick++);
        runner.RecordKeystroke('л', tick++); // та же пара ещё раз, на втором 'о'
        runner.RecordKeystroke('о', tick++);

        Assert.Equal("олол", runner.CurrentLineText);
        Assert.True(runner.IsInCorrectionMode);

        TypeCorrectly(runner, ref tick);

        // Вторая копия той же криптограммы не ставится в очередь — сразу следующая плановая строка.
        Assert.Equal("ов", runner.CurrentLineText);
        Assert.False(runner.IsInCorrectionMode);
    }

    [Fact]
    public void EmptyLesson_HasNoContent()
    {
        var lesson = new Lesson { Number = 1, Title = "Пусто", Goal = "Пусто", Exercises = [] };
        var runner = new LessonRunner(lesson, MakeErrorTable());

        Assert.False(runner.HasContent);
        Assert.Equal(string.Empty, runner.CurrentLineText);
    }

    [Fact]
    public void ProgressFraction_TracksPlannedLinesOnly_NotLoopedRepeats()
    {
        // MakeLesson() = 4 плановые строки ("ол", "ов", "вол", "лов").
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable());
        long tick = 0;

        Assert.Equal(0, runner.CompletedPlannedLines);
        Assert.Equal(0.0, runner.ProgressFraction, precision: 10);

        TypeCorrectly(runner, ref tick);
        Assert.Equal(1, runner.CompletedPlannedLines);
        Assert.Equal(0.25, runner.ProgressFraction, precision: 10);

        TypeCorrectly(runner, ref tick); // "ов"
        TypeCorrectly(runner, ref tick); // "вол"
        TypeCorrectly(runner, ref tick); // "лов" — план исчерпан
        Assert.Equal(4, runner.CompletedPlannedLines);
        Assert.Equal(1.0, runner.ProgressFraction, precision: 10);

        // Зацикленный повтор последнего пункта не должен продолжать растить прогресс сверх 100%.
        TypeCorrectly(runner, ref tick);
        Assert.Equal(1.0, runner.ProgressFraction, precision: 10);
    }

    [Fact]
    public void ProgressFraction_DoesNotCountCorrectiveCryptogramLines()
    {
        var runner = new LessonRunner(MakeLesson(), MakeErrorTable());
        long tick = 0;

        // Строка "ол" (даже с ошибкой) сама по себе — плановая, и засчитывается сразу по
        // завершении; вставленная следом коррекция "олол" — нет.
        runner.RecordKeystroke('л', tick++);
        runner.RecordKeystroke('о', tick++);
        runner.RecordKeystroke('л', tick++);
        Assert.Equal(1, runner.CompletedPlannedLines);
        Assert.True(runner.IsInCorrectionMode);

        TypeCorrectly(runner, ref tick); // отработали "олол" — коррекция, не считается второй раз
        Assert.Equal(1, runner.CompletedPlannedLines);
        Assert.Equal("ов", runner.CurrentLineText);
    }
}
