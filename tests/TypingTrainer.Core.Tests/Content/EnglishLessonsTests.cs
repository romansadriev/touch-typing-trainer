using TypingTrainer.Content.En;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Core.Tests.Content;

public class EnglishLessonsTests
{
    private static readonly IReadOnlyList<Core.Content.Lesson> Lessons = EnglishLessons.All();
    private static readonly KeyboardLayout Layout = EnglishKeyboardLayout.Create();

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
    public void Lessons1To4_WordDrillsOnlyUseLettersLearnedUpToThatLesson(int lessonNumber)
    {
        // Тот же принцип соответствия методике, что и для русской версии: словарные/фразовые
        // строки урока N не должны требовать ещё не пройденной буквы. Криптограммы в эту
        // проверку не входят — они намеренно составлены только из пары, изучаемой в данный
        // момент, и могут содержать не-буквенный знак ("-" в Уроке 4).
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
            if (exercise.Kind == Core.Content.ExerciseKind.Cryptogram)
            {
                continue;
            }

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
    public void Lesson4_FinalPhraseCoversAllLetters()
    {
        // "The quick brown fox jumps over the lazy dog" — классическая панграмма, ей и положено
        // быть здесь: это ровно момент, когда пройден весь алфавит.
        var lesson = Lessons.Single(l => l.Number == 4);
        var lastLine = lesson.Exercises[^1].Lines[^1].ToLowerInvariant();

        for (var c = 'a'; c <= 'z'; c++)
        {
            Assert.Contains(c, lastLine);
        }
    }

    [Fact]
    public void Lesson7_CoversAllPunctuationMarks()
    {
        var lesson = Lessons.Single(l => l.Number == 7);
        var allText = string.Join(' ', lesson.Exercises.SelectMany(e => e.Lines));

        foreach (var mark in new[] { ',', '.', '\'', '"', '?', '!', ':', '/' })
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
        var layout = EnglishKeyboardLayout.Create();
        var layoutChars = layout.AllKeys.Select(k => k.Character).ToHashSet();

        foreach (var lesson in Lessons)
        {
            var uncovered = lesson.Exercises
                .SelectMany(e => e.Lines)
                .SelectMany(line => line)
                .Where(c => c != ' ' && !layoutChars.Contains(c) && !layoutChars.Contains(char.ToLowerInvariant(c)))
                .Distinct()
                .ToList();

            Assert.True(uncovered.Count == 0, $"Lesson {lesson.Number}: characters outside the layout: {string.Concat(uncovered)}");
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

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    public void Lessons5And6_UseFourLetterWords(int lessonNumber)
    {
        var lesson = Lessons.Single(l => l.Number == lessonNumber);
        var words = lesson.Exercises.SelectMany(e => e.Lines).SelectMany(line => line.Split(' '));

        Assert.All(words, word => Assert.Equal(4, word.Length));
    }

    [Fact]
    public void Lesson6_HasLargerVocabularyThanLesson5_TwelveWordsPerLine()
    {
        var lesson5Words = Lessons.Single(l => l.Number == 5).Exercises.SelectMany(e => e.Lines).SelectMany(line => line.Split(' ')).ToHashSet();
        var lesson6Lines = Lessons.Single(l => l.Number == 6).Exercises[0].Lines;
        var lesson6Words = lesson6Lines.SelectMany(line => line.Split(' ')).ToHashSet();

        Assert.True(lesson6Words.Count > lesson5Words.Count);
        Assert.All(lesson6Lines, line => Assert.Equal(12, line.Split(' ').Length));
    }

    [Theory]
    [InlineData(11, "rarorire")]
    [InlineData(12, "arorirer")]
    [InlineData(13, "ratrotritret")]
    [InlineData(15, "stastostiste")]
    public void SyllableLessons_ContainSyllableUnits(int lessonNumber, string unit)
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
    public void PacketWritingLessons_AreLowercaseLettersOnly(int lessonNumber)
    {
        var lesson = Lessons.Single(l => l.Number == lessonNumber);

        // Урок 17 — единственное исключение: его криптограмма основной позиции включает ";".
        Assert.Null(lesson.Stage);
        Assert.All(lesson.Exercises.SelectMany(e => e.Lines), line =>
            Assert.All(line, c => Assert.True(c == ' ' || c is >= 'a' and <= 'z' || (lessonNumber == 17 && c == ';'),
                $"Lesson {lessonNumber}: '{c}' in line {line}")));
    }

    [Fact]
    public void Lesson16_FirstPart_PutsEachWordOnItsOwnLine()
    {
        var lines = Lessons.Single(l => l.Number == 16).Exercises[0].Lines;

        Assert.All(lines, line => Assert.Single(line.Split(' ').Distinct()));
        Assert.Equal(lines.Count, lines.Select(line => line.Split(' ')[0]).Distinct().Count());
    }

    [Fact]
    public void Lesson18_IsConnectedTextTyping()
    {
        var exercise = Assert.Single(Lessons.Single(l => l.Number == 18).Exercises);

        Assert.Equal(Core.Content.ExerciseKind.TextTyping, exercise.Kind);
        Assert.All(exercise.Lines, line => Assert.InRange(line.Length, 1, 65));
    }
}
