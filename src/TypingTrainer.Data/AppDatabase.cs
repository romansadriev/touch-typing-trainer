using Dapper;
using Microsoft.Data.Sqlite;

namespace TypingTrainer.Data;

/// <summary>
/// Локальная SQLite-база прогресса. По умолчанию хранится в
/// %LocalAppData%\TypingTrainer\progress.db — всё офлайн, без сети/аккаунтов.
/// Путь можно переопределить (используется в тестах — временный файл вместо реального профиля пользователя ОС).
/// </summary>
public sealed class AppDatabase
{
    public AppDatabase(string? dbPathOverride = null)
    {
        var path = dbPathOverride ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TypingTrainer",
            "progress.db");

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        ConnectionString = $"Data Source={path}";
        Initialize();
    }

    public string ConnectionString { get; }

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    private void Initialize()
    {
        using var connection = OpenConnection();

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS UserProfiles (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                PreferredLayoutId TEXT NOT NULL
            );
            """);

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS AchievementRecords (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserProfileId TEXT NOT NULL,
                LessonNumber INTEGER NOT NULL,
                LessonTitle TEXT NOT NULL,
                CompletedAt TEXT NOT NULL,
                TotalKeystrokes INTEGER NOT NULL,
                IncorrectKeystrokes INTEGER NOT NULL,
                SpeedStrokesPerMinute REAL NOT NULL
            );
            """);

        connection.Execute(
            "CREATE INDEX IF NOT EXISTS IX_AchievementRecords_UserProfileId ON AchievementRecords(UserProfileId);");

        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS ExamAttempts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserProfileId TEXT NOT NULL,
                Stage TEXT NOT NULL,
                CompletedAt TEXT NOT NULL,
                TotalKeystrokes INTEGER NOT NULL,
                IncorrectKeystrokes INTEGER NOT NULL,
                SpeedStrokesPerMinute REAL NOT NULL
            );
            """);

        connection.Execute(
            "CREATE INDEX IF NOT EXISTS IX_ExamAttempts_UserProfileId ON ExamAttempts(UserProfileId);");

        // Замеры табеля достижений раздела тренировки (см. TrainingMeasurement).
        connection.Execute(
            """
            CREATE TABLE IF NOT EXISTS TrainingMeasurements (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserProfileId TEXT NOT NULL,
                Indicator TEXT NOT NULL,
                MeasuredAt TEXT NOT NULL,
                DurationSeconds INTEGER NOT NULL,
                TotalKeystrokes INTEGER NOT NULL,
                IncorrectKeystrokes INTEGER NOT NULL,
                SpeedStrokesPerMinute REAL NOT NULL
            );
            """);

        connection.Execute(
            "CREATE INDEX IF NOT EXISTS IX_TrainingMeasurements_UserProfileId ON TrainingMeasurements(UserProfileId);");
    }
}
