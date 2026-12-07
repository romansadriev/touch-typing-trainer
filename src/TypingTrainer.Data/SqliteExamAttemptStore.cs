using System.Globalization;
using Dapper;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.Data;

public sealed class SqliteExamAttemptStore(AppDatabase database) : IExamAttemptStore
{
    public void Add(ExamAttemptResult result)
    {
        using var connection = database.OpenConnection();
        connection.Execute(
            """
            INSERT INTO ExamAttempts
                (UserProfileId, Stage, CompletedAt, TotalKeystrokes, IncorrectKeystrokes, SpeedStrokesPerMinute)
            VALUES
                (@UserProfileId, @Stage, @CompletedAt, @TotalKeystrokes, @IncorrectKeystrokes, @SpeedStrokesPerMinute)
            """,
            new
            {
                UserProfileId = result.UserProfileId.ToString(),
                Stage = result.Stage.ToString(),
                CompletedAt = result.CompletedAt.ToString("O", CultureInfo.InvariantCulture),
                result.TotalKeystrokes,
                result.IncorrectKeystrokes,
                result.SpeedStrokesPerMinute,
            });
    }

    public IReadOnlyList<ExamAttemptResult> GetForProfile(Guid userProfileId)
    {
        using var connection = database.OpenConnection();
        return connection.Query<ExamAttemptRow>(
                "SELECT * FROM ExamAttempts WHERE UserProfileId = @Id ORDER BY CompletedAt DESC",
                new { Id = userProfileId.ToString() })
            .Select(MapToModel)
            .ToList();
    }

    private static ExamAttemptResult MapToModel(ExamAttemptRow row) => new(
        Guid.Parse(row.UserProfileId),
        Enum.Parse<ExamStage>(row.Stage),
        DateTimeOffset.Parse(row.CompletedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        row.TotalKeystrokes,
        row.IncorrectKeystrokes,
        row.SpeedStrokesPerMinute);

    private sealed class ExamAttemptRow
    {
        public string UserProfileId { get; init; } = "";
        public string Stage { get; init; } = "";
        public string CompletedAt { get; init; } = "";
        public int TotalKeystrokes { get; init; }
        public int IncorrectKeystrokes { get; init; }
        public double SpeedStrokesPerMinute { get; init; }
    }
}
