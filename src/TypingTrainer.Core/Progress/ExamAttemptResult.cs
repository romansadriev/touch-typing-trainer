namespace TypingTrainer.Core.Progress;

/// <summary>
/// Итог одной попытки экзамена на скорость печати (входного или итогового) — намеренно ОТДЕЛЬНО от
/// <see cref="LessonAttemptResult"/>/<see cref="IAchievementStore"/>: экзамен не привязан к номеру
/// урока, не участвует в разблокировке следующего урока (см. LessonAttemptResult.IsPassed) и не
/// должен засорять табель достижений по урокам — это отдельный, самостоятельный замер.
/// </summary>
public sealed record ExamAttemptResult(
    Guid UserProfileId,
    ExamStage Stage,
    DateTimeOffset CompletedAt,
    int TotalKeystrokes,
    int IncorrectKeystrokes,
    double SpeedStrokesPerMinute)
{
    public double ErrorRate => TotalKeystrokes == 0 ? 0 : (double)IncorrectKeystrokes / TotalKeystrokes;
}
