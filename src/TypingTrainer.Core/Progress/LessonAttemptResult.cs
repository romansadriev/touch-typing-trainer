namespace TypingTrainer.Core.Progress;

/// <summary>
/// Итог одной попытки прохождения урока — то, что попадает в "табель достижений" (Приложение 1
/// книги). В M4 хранится в памяти на время сессии приложения (<c>IAchievementStore</c>);
/// в M5 переезжает в SQLite без изменения этой модели.
/// </summary>
public sealed record LessonAttemptResult(
    Guid UserProfileId,
    int LessonNumber,
    string LessonTitle,
    DateTimeOffset CompletedAt,
    int TotalKeystrokes,
    int IncorrectKeystrokes,
    double SpeedStrokesPerMinute)
{
    public double ErrorRate => TotalKeystrokes == 0 ? 0 : (double)IncorrectKeystrokes / TotalKeystrokes;

    /// <summary>
    /// Порог "хорошо" — та же граница, что уже красит долю ошибок зелёным в UI
    /// (см. ErrorRateToBrushConverter в TypingTrainer.App): не больше 10% ошибок.
    /// </summary>
    public const double PassingErrorRateThreshold = 0.10;

    /// <summary>
    /// Урок засчитан как пройденный (открывает следующий, см. HomeViewModel) только при реальной
    /// попытке — TotalKeystrokes > 0 отсекает "Завершить урок" без единого нажатия клавиши,
    /// которое иначе давало бы ErrorRate = 0 и проходило бы порог "бесплатно".
    /// </summary>
    public bool IsPassed => TotalKeystrokes > 0 && ErrorRate <= PassingErrorRateThreshold;
}
