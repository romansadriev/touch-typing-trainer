using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Core.Tests.Content;

public class RussianLessonsTests
{
    private static readonly IReadOnlyList<Core.Content.Lesson> Lessons = RussianLessons.All();
    private static readonly KeyboardLayout Layout = RussianKeyboardLayout.Create();

    [Fact]
    public void All_ReturnsEighteenLessons_NumberedOneToEighteen_InOrder()
    {
        Assert.Equal(Enumerable.Range(1, 18), Lessons.Select(l => l.Number));
    }

    [Fact]
    public void EveryLesson_HasAtLeastOneExerciseWithAtLeastOneLine()
    {
        foreach (var lesson in Lessons)
        {
            Assert.NotEmpty(lesson.Exercises);
            Assert.All(lesson.Exercises, e => Assert.NotEmpty(e.Lines));
        }
    }

    [Theory]
    [InlineData(1, LearningStage.HomePosition)]
    [InlineData(2, LearningStage.IndexZone)]
    [InlineData(3, LearningStage.MiddleRingZone)]
    [InlineData(4, LearningStage.PinkyZone)]
    [InlineData(7, LearningStage.Punctuation)]
    [InlineData(8, LearningStage.Capitals)]
    [InlineData(9, LearningStage.Digits)]
    public void Lessons_MapToExpectedStage(int lessonNumber, LearningStage expectedStage)
    {
        var lesson = Lessons.Single(l => l.Number == lessonNumber);

        Assert.Equal(expectedStage, lesson.Stage);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Lessons1To4_OnlyUseLettersLearnedUpToThatLesson(int lessonNumber)
    {
        // Ключевая проверка соответствия методике: ни одна строка урока N не должна содержать
        // букву, ещё не пройденную к этому уроку (иначе учащегося просят печатать вслепую то,
        // чего он ещё не может знать).
        var stageForLesson = lessonNumber switch
        {
            1 => LearningStage.HomePosition,
            2 => LearningStage.IndexZone,
            3 => LearningStage.MiddleRingZone,
            4 => LearningStage.PinkyZone,
            _ => throw new ArgumentOutOfRangeException(nameof(lessonNumber)),
        };

        var lastPairOfStage = Layout.PairsForStage(stageForLesson).Last();
        var allowedChars = Layout.KeysLearnedUpTo(lastPairOfStage)
            .Select(k => k.Character)
            .ToHashSet();
        allowedChars.Add(' ');

        var lesson = Lessons.Single(l => l.Number == lessonNumber);

        foreach (var exercise in lesson.Exercises)
        {
            foreach (var line in exercise.Lines)
            {
                foreach (var ch in line)
                {
                    Assert.True(allowedChars.Contains(ch),
                        $"Урок {lessonNumber}: символ '{ch}' в строке \"{line}\" ещё не пройден на стадии {stageForLesson}.");
                }
            }
        }
    }

    [Fact]
    public void Lesson5_RepeatsEveryWordTwelveTimes()
    {
        var lesson = Lessons.Single(l => l.Number == 5);
        var line = lesson.Exercises[0].Lines[0];

        Assert.Equal(12, line.Split(' ').Length);
        Assert.All(line.Split(' '), word => Assert.Equal(line.Split(' ')[0], word));
    }

    [Fact]
    public void Lesson6_ChunksWordsTwelvePerLine()
    {
        var lesson = Lessons.Single(l => l.Number == 6);
        var lines = lesson.Exercises[0].Lines;

        Assert.All(lines.Take(lines.Count - 1), line => Assert.Equal(12, line.Split(' ').Length));
    }

    [Fact]
    public void Lesson7_CoversAllEightPunctuationMarks()
    {
        var lesson = Lessons.Single(l => l.Number == 7);
        var allText = string.Join(' ', lesson.Exercises.SelectMany(e => e.Lines));

        foreach (var mark in new[] { ',', '.', ':', '"', '?', '!', '-', '/' })
        {
            Assert.Contains(mark, allText);
        }
    }

    [Fact]
    public void Lesson8_ContainsCapitalLetters()
    {
        var lesson = Lessons.Single(l => l.Number == 8);
        var allText = string.Join(' ', lesson.Exercises.SelectMany(e => e.Lines));

        Assert.Contains(allText, char.IsUpper);
    }

    [Fact]
    public void Lesson9_LastExerciseCoversAllTenDigits()
    {
        var lesson = Lessons.Single(l => l.Number == 9);
        var lastExerciseText = string.Join(' ', lesson.Exercises[^1].Lines);

        for (var digit = '0'; digit <= '9'; digit++)
        {
            Assert.Contains(digit, lastExerciseText);
        }
    }

    [Fact]
    public void EveryLesson_UsesOnlyKeysCoveredByTheLayout()
    {
        // Символ вне раскладки либо не набирается вовсе, либо гасит подсветку клавиши и пальца
        // (см. ExamTextTests) — в том числе латинская буква, неотличимая на глаз от русской.
        var layoutChars = Layout.AllKeys.Select(k => k.Character).ToHashSet();

        foreach (var lesson in Lessons)
        {
            var uncovered = lesson.Exercises
                .SelectMany(e => e.Lines)
                .SelectMany(line => line)
                .Where(c => c != ' ' && !layoutChars.Contains(c) && !layoutChars.Contains(char.ToLowerInvariant(c)))
                .Distinct()
                .ToList();

            Assert.True(uncovered.Count == 0, $"Урок {lesson.Number}: символы вне раскладки: {string.Concat(uncovered)}");
        }
    }

    [Fact]
    public void EveryLesson_HasTranslatedTitleAndGoal()
    {
        Assert.All(Lessons, lesson =>
        {
            Assert.False(string.IsNullOrWhiteSpace(lesson.TitleTranslation));
            Assert.False(string.IsNullOrWhiteSpace(lesson.GoalTranslation));
        });
    }

    [Fact]
    public void Lesson6_UsesTheFullWordListOfExercise6()
    {
        var lesson = Lessons.Single(l => l.Number == 6);
        var words = lesson.Exercises[0].Lines.SelectMany(line => line.Split(' ')).ToList();

        // Как упр. 6 книги: 18 строк по 12 слов, а не повтор словника Урока 5.
        Assert.Equal(18 * 12, words.Count);
        Assert.Contains("пюре", words);
    }

    [Theory]
    [InlineData(11, "рарорире")]
    [InlineData(12, "арорирер")]
    [InlineData(13, "равровриврев")]
    [InlineData(15, "прапроприпре")]
    public void SyllableLessons_ContainTheBookSyllableUnits(int lessonNumber, string unit)
    {
        var lesson = Lessons.Single(l => l.Number == lessonNumber);
        var units = lesson.Exercises.SelectMany(e => e.Lines).SelectMany(line => line.Split(' '));

        Assert.Contains(unit, units);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    public void PacketWritingLessons_AreLowercaseWordsWithoutPunctuation(int lessonNumber)
    {
        var lesson = Lessons.Single(l => l.Number == lessonNumber);

        Assert.Null(lesson.Stage);
        Assert.All(lesson.Exercises.SelectMany(e => e.Lines), line =>
            Assert.All(line, c => Assert.True(c == ' ' || c is >= 'а' and <= 'я', $"Урок {lessonNumber}: '{c}' в строке {line}")));
    }

    [Fact]
    public void Lesson16_FirstPart_PutsEachWordOnItsOwnLine()
    {
        var lesson = Lessons.Single(l => l.Number == 16);
        var lines = lesson.Exercises[0].Lines;

        Assert.All(lines, line => Assert.Single(line.Split(' ').Distinct()));
        Assert.Equal(lines.Count, lines.Select(line => line.Split(' ')[0]).Distinct().Count());
    }

    [Fact]
    public void Lesson18_IsConnectedTextTyping()
    {
        var lesson = Lessons.Single(l => l.Number == 18);

        var exercise = Assert.Single(lesson.Exercises);
        Assert.Equal(Core.Content.ExerciseKind.TextTyping, exercise.Kind);
        Assert.StartsWith("Утро в парке", exercise.Lines[0]);
    }
}
