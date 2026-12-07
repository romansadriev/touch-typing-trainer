using System.Globalization;
using Dapper;
using TypingTrainer.Core.Training;

namespace TypingTrainer.Data;

public sealed class SqliteTrainingMeasurementStore(AppDatabase database) : ITrainingMeasurementStore
{
    public void Add(TrainingMeasurement measurement)
    {
        using var connection = database.OpenConnection();
        connection.Execute(
            """
            INSERT INTO TrainingMeasurements
                (UserProfileId, Indicator, MeasuredAt, DurationSeconds, TotalKeystrokes, IncorrectKeystrokes, SpeedStrokesPerMinute)
            VALUES
                (@UserProfileId, @Indicator, @MeasuredAt, @DurationSeconds, @TotalKeystrokes, @IncorrectKeystrokes, @SpeedStrokesPerMinute)
            """,
            new
            {
                UserProfileId = measurement.UserProfileId.ToString(),
                Indicator = measurement.Indicator.ToString(),
                MeasuredAt = measurement.MeasuredAt.ToString("O", CultureInfo.InvariantCulture),
                measurement.DurationSeconds,
                measurement.TotalKeystrokes,
                measurement.IncorrectKeystrokes,
                measurement.SpeedStrokesPerMinute,
            });
    }

    public IReadOnlyList<TrainingMeasurement> GetForProfile(Guid userProfileId)
    {
        using var connection = database.OpenConnection();
        return connection.Query<TrainingMeasurementRow>(
                "SELECT * FROM TrainingMeasurements WHERE UserProfileId = @Id ORDER BY MeasuredAt DESC",
                new { Id = userProfileId.ToString() })
            // Показатель, которого нет в текущей версии enum (например, переименован), пропускаем, а не падаем.
            .Where(row => Enum.TryParse<TrainingIndicator>(row.Indicator, out _))
            .Select(MapToModel)
            .ToList();
    }

    private static TrainingMeasurement MapToModel(TrainingMeasurementRow row) => new(
        Guid.Parse(row.UserProfileId),
        Enum.Parse<TrainingIndicator>(row.Indicator),
        DateTimeOffset.Parse(row.MeasuredAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        row.DurationSeconds,
        row.TotalKeystrokes,
        row.IncorrectKeystrokes,
        row.SpeedStrokesPerMinute);

    private sealed class TrainingMeasurementRow
    {
        public string UserProfileId { get; init; } = "";
        public string Indicator { get; init; } = "";
        public string MeasuredAt { get; init; } = "";
        public int DurationSeconds { get; init; }
        public int TotalKeystrokes { get; init; }
        public int IncorrectKeystrokes { get; init; }
        public double SpeedStrokesPerMinute { get; init; }
    }
}
