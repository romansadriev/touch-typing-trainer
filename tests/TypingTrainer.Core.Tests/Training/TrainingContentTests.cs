using TypingTrainer.Content.En;
using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Content;
using TypingTrainer.Core.Engine;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Training;

namespace TypingTrainer.Core.Tests.Training;

public class TrainingContentTests
{
    public static TheoryData<string> Languages => new() { "ru", "en" };

    private static (TrainingCourse Course, KeyboardLayout Layout) For(string language) => language == "ru"
        ? (RussianTraining.Create(), RussianKeyboardLayout.Create())
        : (EnglishTraining.Create(), EnglishKeyboardLayout.Create());

    [Theory]
    [MemberData(nameof(Languages))]
    public void Course_HasExactlyOneDrillForEveryIndicator(string language)
    {
        var (course, _) = For(language);

        Assert.Equal(Enum.GetValues<TrainingIndicator>().Order(), course.Drills.Select(d => d.Indicator).Order());
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Course_EveryDrillHasMaterialAndTranslation(string language)
    {
        var (course, _) = For(language);

        Assert.All(course.Drills, drill =>
        {
            Assert.NotEmpty(drill.MeasurementLines);
            Assert.NotEmpty(drill.PracticeExercises);
            Assert.All(drill.PracticeExercises, e => Assert.NotEmpty(e.Lines));
            Assert.False(string.IsNullOrWhiteSpace(drill.TitleTranslation));
            Assert.False(string.IsNullOrWhiteSpace(drill.DescriptionTranslation));
        });
        Assert.True(course.Texts.Count >= 3);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Course_AllMaterialUsesOnlyLayoutKeys(string language)
    {
        var (course, layout) = For(language);
        var layoutChars = layout.AllKeys.Select(k => k.Character).ToHashSet();

        var lines = course.Drills
            .SelectMany(d => d.MeasurementLines.Concat(d.PracticeExercises.SelectMany(e => e.Lines)))
            .Concat(course.Texts.SelectMany(t => t));

        var uncovered = lines
            .SelectMany(line => line)
            .Where(c => c != ' ' && !layoutChars.Contains(c) && !layoutChars.Contains(char.ToLowerInvariant(c)))
            .Distinct()
            .ToList();

        Assert.Empty(uncovered);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Course_TextsAreWrappedToLessonLineWidth(string language)
    {
        var (course, _) = For(language);

        Assert.All(course.Texts.SelectMany(t => t), line => Assert.InRange(line.Length, 1, 65));
    }

    [Fact]
    public void TextFor_RotatesThroughTexts()
    {
        var course = RussianTraining.Create();

        Assert.Same(course.Texts[0], course.TextFor(0));
        Assert.Same(course.Texts[1], course.TextFor(1));
        Assert.Same(course.Texts[0], course.TextFor(course.Texts.Count));
    }

    [Fact]
    public void Russian_SyllableAndEndingMeasurementsUseBookUnits()
    {
        var course = RussianTraining.Create();

        Assert.StartsWith("рарорире ", course.DrillFor(TrainingIndicator.Syllables10).MeasurementLines[0]);
        Assert.StartsWith("трактроктриктрек ", course.DrillFor(TrainingIndicator.Syllables1101).MeasurementLines[0]);
        Assert.StartsWith("парлпорлпирлперл ", course.DrillFor(TrainingIndicator.Syllables1011).MeasurementLines[0]);
        Assert.StartsWith("тьльсьнь ", course.DrillFor(TrainingIndicator.Endings2).MeasurementLines[0]);
        Assert.StartsWith("выйлыйтыйный ", course.DrillFor(TrainingIndicator.Endings3).MeasurementLines[0]);
        Assert.All(course.DrillFor(TrainingIndicator.AnchorPairCryptogram).MeasurementLines[0], c => Assert.True(c is 'о' or 'л' or ' '));
    }

    [Fact]
    public void MeasurementFromSession_CountsCorrectStrokesOverWholeDuration()
    {
        var session = new TypingSession();
        for (var i = 0; i < 40; i++)
        {
            session.Record('а', 'а', i);
        }

        session.Record('а', 'о', 41);

        var measurement = TrainingMeasurement.FromSession(Guid.NewGuid(), TrainingIndicator.Text, DateTimeOffset.UtcNow, durationSeconds: 30, session);

        // 40 верных знаков за 30 секунд = 80 уд/мин, неверное нажатие не печатает знак.
        Assert.Equal(80, measurement.SpeedStrokesPerMinute, precision: 6);
        Assert.Equal(41, measurement.TotalKeystrokes);
        Assert.Equal(1, measurement.IncorrectKeystrokes);
    }

    [Fact]
    public void GenerateFourLetterDrillLines_BuildsBookUnits()
    {
        Assert.Equal("трактроктриктрек", SyllableDrillGenerator.BuildFourLetterUnit("трк", SyllableType.FourLetter1101, ['а', 'о', 'и', 'е']));
        Assert.Equal("парлпорлпирлперл", SyllableDrillGenerator.BuildFourLetterUnit("прл", SyllableType.FourLetter1011, ['а', 'о', 'и', 'е']));
        Assert.Throws<ArgumentException>(() => SyllableDrillGenerator.BuildFourLetterUnit("тр", SyllableType.FourLetter1101, ['а']));
        Assert.Throws<ArgumentException>(() => SyllableDrillGenerator.BuildFourLetterUnit("трк", SyllableType.ThreeLetter110, ['а']));
    }

    [Fact]
    public void GenerateEndingsLines_LettersLineThenEndingsLines()
    {
        var lines = SyllableDrillGenerator.GenerateEndingsLines("тлсн", "тьльсьнь", unitsPerLine: 2, endingsLineCount: 2);

        Assert.Equal(["тлснтлсн тлснтлсн", "тьльсьнь тьльсьнь", "тьльсьнь тьльсьнь"], lines);
    }

    [Fact]
    public void WrapText_BreaksAtWordBoundariesWithinWidth()
    {
        var lines = WordDrillHelper.WrapText("один два три четыре пять", maxLineLength: 10);

        Assert.Equal(["один два", "три четыре", "пять"], lines);
    }
}
