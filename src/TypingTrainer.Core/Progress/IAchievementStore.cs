namespace TypingTrainer.Core.Progress;

/// <summary>
/// Табель достижений: хранилище результатов попыток. В M4 — реализация в памяти (сессия
/// приложения), в M5 заменяется на SQLite-репозиторий (TypingTrainer.Data) без изменения этого
/// контракта и без изменения ViewModel'ей, которые от него зависят.
/// </summary>
public interface IAchievementStore
{
    void Add(LessonAttemptResult result);

    IReadOnlyList<LessonAttemptResult> GetForProfile(Guid userProfileId);
}
