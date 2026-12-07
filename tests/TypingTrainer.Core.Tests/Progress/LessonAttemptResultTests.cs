using TypingTrainer.Core.Progress;

namespace TypingTrainer.Core.Tests.Progress;

public class LessonAttemptResultTests
{
    private static LessonAttemptResult Make(int total, int incorrect) =>
        new(Guid.NewGuid(), 1, "Урок", DateTimeOffset.UtcNow, total, incorrect, SpeedStrokesPerMinute: 0);

    [Fact]
    public void IsPassed_True_AtOrBelowTenPercentErrors()
    {
        Assert.True(Make(total: 100, incorrect: 10).IsPassed);
        Assert.True(Make(total: 100, incorrect: 0).IsPassed);
    }

    [Fact]
    public void IsPassed_False_AboveTenPercentErrors()
    {
        Assert.False(Make(total: 100, incorrect: 11).IsPassed);
    }

    [Fact]
    public void IsPassed_False_WithZeroKeystrokes()
    {
        // ErrorRate для TotalKeystrokes == 0 равен 0 (см. ErrorRate), но "пройти" урок, ничего не
        // напечатав, нажав сразу "Завершить урок", не должно засчитываться — иначе гейтинг
        // следующего урока (HomeViewModel) обходится бесплатно.
        var result = Make(total: 0, incorrect: 0);

        Assert.Equal(0, result.ErrorRate);
        Assert.False(result.IsPassed);
    }
}
