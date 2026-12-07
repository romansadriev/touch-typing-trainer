using TypingTrainer.Core.Engine;

namespace TypingTrainer.Core.Tests.Engine;

public class TypingSessionTests
{
    [Fact]
    public void EmptySession_HasZeroedMetrics()
    {
        var session = new TypingSession();

        Assert.Equal(0, session.TotalKeystrokes);
        Assert.Equal(0, session.CorrectKeystrokes);
        Assert.Equal(0, session.IncorrectKeystrokes);
        Assert.Equal(0, session.ErrorRate);
        Assert.Equal(0, session.SpeedStrokesPerMinute);
    }

    [Fact]
    public void Record_TracksCorrectAndIncorrectSeparately()
    {
        var session = new TypingSession();

        session.Record('о', 'о', 0);
        session.Record('л', 'к', 1);
        session.Record('в', 'в', 2);

        Assert.Equal(3, session.TotalKeystrokes);
        Assert.Equal(2, session.CorrectKeystrokes);
        Assert.Equal(1, session.IncorrectKeystrokes);
        Assert.Equal(1.0 / 3.0, session.ErrorRate, precision: 10);
    }

    [Fact]
    public void SpeedStrokesPerMinute_ComputedFromElapsedTimeBetweenFirstAndLastEvent()
    {
        var session = new TypingSession();
        const long oneMinuteInTicks = 60 * TimeSpan.TicksPerSecond;

        session.Record('о', 'о', 0);
        session.Record('л', 'л', oneMinuteInTicks);

        Assert.Equal(2.0, session.SpeedStrokesPerMinute, precision: 10);
    }

    [Fact]
    public void SpeedStrokesPerMinute_IsZero_WithFewerThanTwoEvents()
    {
        var session = new TypingSession();
        session.Record('о', 'о', 0);

        Assert.Equal(0, session.SpeedStrokesPerMinute);
    }
}
