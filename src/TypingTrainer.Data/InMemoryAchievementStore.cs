using TypingTrainer.Core.Progress;

namespace TypingTrainer.Data;

/// <summary>
/// Реализация табеля достижений в памяти процесса (без диска) — годится для тестов и как
/// референс-реализация контракта <see cref="IAchievementStore"/>. Боевая реализация —
/// <see cref="SqliteAchievementStore"/>.
/// </summary>
public sealed class InMemoryAchievementStore : IAchievementStore
{
    private readonly List<LessonAttemptResult> _results = [];

    public void Add(LessonAttemptResult result) => _results.Add(result);

    public IReadOnlyList<LessonAttemptResult> GetForProfile(Guid userProfileId) =>
        _results.Where(r => r.UserProfileId == userProfileId).ToList();
}
