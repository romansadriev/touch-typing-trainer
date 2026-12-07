using System.Globalization;
using Dapper;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.Data;

public sealed class SqliteAchievementStore(AppDatabase database) : IAchievementStore
{
    public void Add(LessonAttemptResult result)
    {
        using var connection = database.OpenConnection();
        connection.Execute(
            """
            INSERT INTO AchievementRecords
                (UserProfileId, LessonNumber, LessonTitle, CompletedAt, TotalKeystrokes, IncorrectKeystrokes, SpeedStrokesPerMinute)
            VALUES
                (@UserProfileId, @LessonNumber, @LessonTitle, @CompletedAt, @TotalKeystrokes, @IncorrectKeystrokes, @SpeedStrokesPerMinute)
            """,
            new
            {
                UserProfileId = result.UserProfileId.ToString(),
                result.LessonNumber,
                result.LessonTitle,
                CompletedAt = result.CompletedAt.ToString("O", CultureInfo.InvariantCulture),
                result.TotalKeystrokes,
                result.IncorrectKeystrokes,
                result.SpeedStrokesPerMinute,
            });
    }

    public IReadOnlyList<LessonAttemptResult> GetForProfile(Guid userProfileId)
    {
        using var connection = database.OpenConnection();
        return connection.Query<AchievementRow>(
                "SELECT * FROM AchievementRecords WHERE UserProfileId = @Id ORDER BY CompletedAt DESC",
                new { Id = userProfileId.ToString() })
            .Select(MapToModel)
            .ToList();
    }

    private static LessonAttemptResult MapToModel(AchievementRow row) => new(
        Guid.Parse(row.UserProfileId),
        row.LessonNumber,
        row.LessonTitle,
        DateTimeOffset.Parse(row.CompletedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        row.TotalKeystrokes,
        row.IncorrectKeystrokes,
        row.SpeedStrokesPerMinute);

    private sealed class AchievementRow
    {
        public string UserProfileId { get; init; } = "";
        public int LessonNumber { get; init; }
        public string LessonTitle { get; init; } = "";
        public string CompletedAt { get; init; } = "";
        public int TotalKeystrokes { get; init; }
        public int IncorrectKeystrokes { get; init; }
        public double SpeedStrokesPerMinute { get; init; }
    }
}
