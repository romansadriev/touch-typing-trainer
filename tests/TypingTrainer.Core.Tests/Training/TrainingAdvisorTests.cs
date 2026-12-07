using TypingTrainer.Core.Training;

namespace TypingTrainer.Core.Tests.Training;

public class TrainingAdvisorTests
{
    private static readonly Guid Profile = Guid.NewGuid();
    private static readonly DateTimeOffset Start = new(2026, 9, 1, 10, 0, 0, TimeSpan.Zero);

    private static TrainingMeasurement M(TrainingIndicator indicator, double speed, int minutesLater = 0) =>
        new(Profile, indicator, Start.AddMinutes(minutesLater), indicator == TrainingIndicator.Text ? 60 : 30, 100, 0, speed);

    // Все показатели в норме относительно текста 100 уд/мин.
    private static List<TrainingMeasurement> AllInNorm() =>
    [
        M(TrainingIndicator.Text, 100),
        M(TrainingIndicator.Syllables10, 150, 1),
        M(TrainingIndicator.Syllables01, 150, 2),
        M(TrainingIndicator.Syllables101, 150, 3),
        M(TrainingIndicator.Syllables110, 150, 4),
        M(TrainingIndicator.VowelCryptogram, 100, 5),
        M(TrainingIndicator.AnchorPairCryptogram, 140, 6),
        M(TrainingIndicator.Endings2, 150, 7),
        M(TrainingIndicator.Endings3, 150, 8),
    ];

    [Fact]
    public void Recommend_WithoutTextMeasurement_AsksToMeasureTextFirst()
    {
        var recommendations = TrainingAdvisor.Recommend([M(TrainingIndicator.Syllables10, 150)]);

        var single = Assert.Single(recommendations);
        Assert.Equal(TrainingIndicator.Text, single.Indicator);
        Assert.Equal(RecommendationReason.MeasureTextFirst, single.Reason);
    }

    [Fact]
    public void Recommend_SyllablesSlowerThanTextPlusForty_RecommendsTheSlowestSyllableType()
    {
        var measurements = AllInNorm();
        measurements.Add(M(TrainingIndicator.Syllables101, 120, 20));
        measurements.Add(M(TrainingIndicator.Syllables01, 130, 21));

        var first = TrainingAdvisor.Recommend(measurements)[0];

        Assert.Equal(TrainingIndicator.Syllables101, first.Indicator);
        Assert.Equal(RecommendationReason.SyllablesBehindText, first.Reason);
        Assert.Equal(120, first.CurrentSpeed);
        Assert.Equal(140, first.TargetSpeed);
    }

    [Fact]
    public void Recommend_UsesLatestMeasurementPerIndicator()
    {
        var measurements = AllInNorm();
        measurements.Add(M(TrainingIndicator.Syllables10, 100, -60)); // старый медленный замер

        Assert.DoesNotContain(TrainingAdvisor.Recommend(measurements), r => r.Reason == RecommendationReason.SyllablesBehindText);
    }

    [Fact]
    public void Recommend_VowelsLaggingMoreThanTwenty_RecommendsVowelCryptogram()
    {
        var measurements = AllInNorm();
        measurements.Add(M(TrainingIndicator.VowelCryptogram, 70, 20));

        Assert.Contains(TrainingAdvisor.Recommend(measurements),
            r => r.Indicator == TrainingIndicator.VowelCryptogram && r.Reason == RecommendationReason.VowelsBehindText);
    }

    [Fact]
    public void Recommend_AnchorPairLeadBelowThirty_RecommendsAnchorPair()
    {
        var measurements = AllInNorm();
        measurements.Add(M(TrainingIndicator.AnchorPairCryptogram, 120, 20));

        Assert.Contains(TrainingAdvisor.Recommend(measurements),
            r => r.Indicator == TrainingIndicator.AnchorPairCryptogram && r.Reason == RecommendationReason.AnchorPairTooCloseToText);
    }

    [Fact]
    public void Recommend_CryptogramsOfHomeRowAndKeyboard_OnlyWithPacketWriting()
    {
        // Текст 100 уд/мин: пакетного письма ещё нет — криптограммы основной позиции не предлагаются.
        Assert.DoesNotContain(TrainingAdvisor.Recommend(AllInNorm()),
            r => r.Indicator is TrainingIndicator.HomeRowCryptogram or TrainingIndicator.FullKeyboardCryptogram);

        // Пример книги: текст 125, криптограмма 80 — тренировать.
        List<TrainingMeasurement> packetWriter =
        [
            M(TrainingIndicator.Text, 125),
            M(TrainingIndicator.Syllables10, 180, 1),
            M(TrainingIndicator.Syllables01, 180, 2),
            M(TrainingIndicator.Syllables101, 180, 3),
            M(TrainingIndicator.Syllables110, 180, 4),
            M(TrainingIndicator.VowelCryptogram, 125, 5),
            M(TrainingIndicator.AnchorPairCryptogram, 170, 6),
            M(TrainingIndicator.HomeRowCryptogram, 80, 7),
        ];

        Assert.Contains(TrainingAdvisor.Recommend(packetWriter),
            r => r.Indicator == TrainingIndicator.HomeRowCryptogram && r.Reason == RecommendationReason.CryptogramBehindPacketWriting);
    }

    [Fact]
    public void Recommend_FourLetterSyllables_OnlyFromTextSpeed140()
    {
        var slow = AllInNorm();
        Assert.DoesNotContain(TrainingAdvisor.Recommend(slow, maxCount: 10),
            r => r.Indicator is TrainingIndicator.Syllables1101 or TrainingIndicator.Syllables1011);

        List<TrainingMeasurement> fast =
        [
            M(TrainingIndicator.Text, 150),
            M(TrainingIndicator.Syllables10, 200, 1),
            M(TrainingIndicator.Syllables01, 200, 2),
            M(TrainingIndicator.Syllables101, 200, 3),
            M(TrainingIndicator.Syllables110, 200, 4),
        ];
        Assert.Contains(TrainingAdvisor.Recommend(fast, maxCount: 10),
            r => r.Indicator is TrainingIndicator.Syllables1101 or TrainingIndicator.Syllables1011);
    }

    [Fact]
    public void Recommend_AllInNorm_SuggestsTheStalestIndicatorToKeepInRotation()
    {
        var single = Assert.Single(TrainingAdvisor.Recommend(AllInNorm()));

        Assert.Equal(TrainingIndicator.Syllables10, single.Indicator);
        Assert.Equal(RecommendationReason.KeepInRotation, single.Reason);
    }

    [Fact]
    public void Recommend_ComparesWithOneMinuteTextMeasurement_EvenIfLongerOneIsNewer()
    {
        var measurements = AllInNorm();
        // Новый пятиминутный замер медленнее — нормы не должны от него "проседать".
        measurements.Add(new TrainingMeasurement(Profile, TrainingIndicator.Text, Start.AddMinutes(30), 300, 400, 4, 60));
        measurements.Add(M(TrainingIndicator.Syllables110, 130, 31));

        var syllables = Assert.Single(TrainingAdvisor.Recommend(measurements), r => r.Indicator == TrainingIndicator.Syllables110);

        Assert.Equal(RecommendationReason.SyllablesBehindText, syllables.Reason);
        Assert.Equal(140, syllables.TargetSpeed);
    }

    [Fact]
    public void Recommend_RespectsMaxCount()
    {
        Assert.Equal(2, TrainingAdvisor.Recommend([M(TrainingIndicator.Text, 100)], maxCount: 2).Count);
    }

    [Theory]
    [InlineData(new double[] { 128, 132, 130 }, 115)]
    [InlineData(new double[] { 79, 81, 80 }, 75)]
    public void DetectPlateau_ThreeFlatTextMeasurementsInPlateauZone(double[] speeds, int expectedFrom)
    {
        var measurements = speeds.Select((s, i) => M(TrainingIndicator.Text, s, i));

        Assert.Equal(expectedFrom, TrainingAdvisor.DetectPlateau(measurements)?.From);
    }

    [Fact]
    public void DetectPlateau_IgnoresMeasurementsOfOtherDuration()
    {
        List<TrainingMeasurement> measurements =
        [
            M(TrainingIndicator.Text, 128, 0),
            M(TrainingIndicator.Text, 131, 1),
            new(Profile, TrainingIndicator.Text, Start.AddMinutes(2), 300, 500, 5, 110), // пятиминутный — медленнее
            M(TrainingIndicator.Text, 130, 3),
        ];

        Assert.Equal(115, TrainingAdvisor.DetectPlateau(measurements)?.From);
    }

    [Theory]
    [InlineData(new double[] { 110, 125, 140 })] // растёт
    [InlineData(new double[] { 100, 101, 102 })] // стоит, но не в зоне плато
    [InlineData(new double[] { 130, 130 })]       // мало замеров
    public void DetectPlateau_NoPlateau(double[] speeds)
    {
        var measurements = speeds.Select((s, i) => M(TrainingIndicator.Text, s, i));

        Assert.Null(TrainingAdvisor.DetectPlateau(measurements));
    }
}
