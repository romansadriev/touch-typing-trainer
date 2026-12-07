using TypingTrainer.Core.Engine;

namespace TypingTrainer.Core.Training;

/// <summary>
/// Один замер скорости для табеля достижений. Замер — отрезок фиксированной длительности (по книге
/// 30 секунд, для текста — 1, 3 или 5 минут), а не "сколько получилось": важна не абсолютная
/// величина, а прирост от замера к замеру, и сравнивать можно только замеры одинаковой длины.
/// </summary>
public sealed record TrainingMeasurement(
    Guid UserProfileId,
    TrainingIndicator Indicator,
    DateTimeOffset MeasuredAt,
    int DurationSeconds,
    int TotalKeystrokes,
    int IncorrectKeystrokes,
    double SpeedStrokesPerMinute)
{
    /// <summary>Длительность замера по книге для всех показателей, кроме текста.</summary>
    public const int StandardDurationSeconds = 30;

    public double ErrorRate => TotalKeystrokes == 0 ? 0 : (double)IncorrectKeystrokes / TotalKeystrokes;

    /// <summary>
    /// Скорость — напечатанные знаки за всю длительность замера. Неверное нажатие символ не
    /// печатает (см. LessonRunner), поэтому считаются только верные нажатия; и делится на
    /// длительность замера целиком, а не на время между первым и последним нажатием, как в уроке:
    /// пауза в конце замера — тоже часть результата.
    /// </summary>
    public static TrainingMeasurement FromSession(
        Guid userProfileId,
        TrainingIndicator indicator,
        DateTimeOffset measuredAt,
        int durationSeconds,
        TypingSession session)
    {
        if (durationSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds), "Длительность замера должна быть положительной.");
        }

        return new TrainingMeasurement(
            userProfileId,
            indicator,
            measuredAt,
            durationSeconds,
            session.TotalKeystrokes,
            session.IncorrectKeystrokes,
            session.CorrectKeystrokes / (durationSeconds / 60.0));
    }
}
