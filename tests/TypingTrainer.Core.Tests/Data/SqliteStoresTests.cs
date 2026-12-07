using TypingTrainer.Core.Progress;
using TypingTrainer.Core.Training;
using TypingTrainer.Data;

namespace TypingTrainer.Core.Tests.Data;

/// <summary>
/// Тесты гоняются на временном файле SQLite (не трогают реальный %LocalAppData% пользователя),
/// который создаётся заново для каждого теста и удаляется по завершении.
/// </summary>
public sealed class SqliteStoresTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"typingtrainer-test-{Guid.NewGuid():N}.db");
    private readonly AppDatabase _database;

    public SqliteStoresTests()
    {
        _database = new AppDatabase(_dbPath);
    }

    public void Dispose()
    {
        SqliteConnectionPoolWorkaround();
        File.Delete(_dbPath);
    }

    // Microsoft.Data.Sqlite держит пул соединений; принудительно его очищаем, чтобы файл
    // гарантированно освободился перед удалением.
    private static void SqliteConnectionPoolWorkaround() => Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();

    [Fact]
    public void UserProfileStore_Create_ThenGetAll_ReturnsCreatedProfile()
    {
        var store = new SqliteUserProfileStore(_database);

        var created = store.Create("Рома", "ru-YCUKEN");
        var all = store.GetAll();

        var found = Assert.Single(all);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Рома", found.Name);
        Assert.Equal("ru-YCUKEN", found.PreferredLayoutId);
    }

    [Fact]
    public void UserProfileStore_Rename_UpdatesName()
    {
        var store = new SqliteUserProfileStore(_database);
        var profile = store.Create("Старое имя", "ru-YCUKEN");

        store.Rename(profile.Id, "Новое имя");

        var updated = Assert.Single(store.GetAll());
        Assert.Equal("Новое имя", updated.Name);
    }

    [Fact]
    public void UserProfileStore_Delete_RemovesProfile_AndCascadesAchievements()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var achievementStore = new SqliteAchievementStore(_database);
        var profile = profileStore.Create("Удаляемый", "ru-YCUKEN");
        achievementStore.Add(new LessonAttemptResult(profile.Id, 1, "Урок 1", DateTimeOffset.UtcNow, 50, 5, 120));

        profileStore.Delete(profile.Id);

        Assert.Empty(profileStore.GetAll());
        Assert.Empty(achievementStore.GetForProfile(profile.Id));
    }

    [Fact]
    public void UserProfileStore_Delete_AlsoCascadesExamAttempts()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var examStore = new SqliteExamAttemptStore(_database);
        var deleted = profileStore.Create("Удаляемый", "ru-YCUKEN");
        var kept = profileStore.Create("Остаётся", "ru-YCUKEN");
        examStore.Add(new ExamAttemptResult(deleted.Id, ExamStage.Initial, DateTimeOffset.UtcNow, 200, 10, 140));
        examStore.Add(new ExamAttemptResult(kept.Id, ExamStage.Initial, DateTimeOffset.UtcNow, 210, 8, 150));

        profileStore.Delete(deleted.Id);

        Assert.Empty(examStore.GetForProfile(deleted.Id));
        Assert.Single(examStore.GetForProfile(kept.Id));
    }

    [Fact]
    public void UserProfileStore_Delete_AlsoCascadesTrainingMeasurements()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var measurementStore = new SqliteTrainingMeasurementStore(_database);
        var deleted = profileStore.Create("Удаляемый", "ru-YCUKEN");
        var kept = profileStore.Create("Остаётся", "ru-YCUKEN");
        measurementStore.Add(new TrainingMeasurement(deleted.Id, TrainingIndicator.Text, DateTimeOffset.UtcNow, 60, 150, 2, 148));
        measurementStore.Add(new TrainingMeasurement(kept.Id, TrainingIndicator.Text, DateTimeOffset.UtcNow, 60, 120, 1, 119));

        profileStore.Delete(deleted.Id);

        Assert.Empty(measurementStore.GetForProfile(deleted.Id));
        Assert.Single(measurementStore.GetForProfile(kept.Id));
    }

    [Fact]
    public void AchievementStore_Add_ThenGetForProfile_ReturnsOnlyThatProfilesResults()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var achievementStore = new SqliteAchievementStore(_database);
        var profileA = profileStore.Create("A", "ru-YCUKEN");
        var profileB = profileStore.Create("B", "ru-YCUKEN");

        achievementStore.Add(new LessonAttemptResult(profileA.Id, 1, "Урок 1", DateTimeOffset.UtcNow, 60, 6, 130));
        achievementStore.Add(new LessonAttemptResult(profileB.Id, 2, "Урок 2", DateTimeOffset.UtcNow, 70, 7, 140));

        var resultsA = achievementStore.GetForProfile(profileA.Id);

        var onlyResult = Assert.Single(resultsA);
        Assert.Equal(1, onlyResult.LessonNumber);
        Assert.Equal(60, onlyResult.TotalKeystrokes);
    }

    [Fact]
    public void AchievementStore_GetForProfile_OrdersByCompletedAtDescending()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var achievementStore = new SqliteAchievementStore(_database);
        var profile = profileStore.Create("A", "ru-YCUKEN");
        var older = DateTimeOffset.UtcNow.AddHours(-1);
        var newer = DateTimeOffset.UtcNow;

        achievementStore.Add(new LessonAttemptResult(profile.Id, 1, "Урок 1", older, 60, 6, 130));
        achievementStore.Add(new LessonAttemptResult(profile.Id, 2, "Урок 2", newer, 70, 7, 140));

        var results = achievementStore.GetForProfile(profile.Id);

        Assert.Equal(2, results[0].LessonNumber);
        Assert.Equal(1, results[1].LessonNumber);
    }

    [Fact]
    public void ExamAttemptStore_Add_ThenGetForProfile_ReturnsOnlyThatProfilesResults()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var examAttemptStore = new SqliteExamAttemptStore(_database);
        var profileA = profileStore.Create("A", "ru-YCUKEN");
        var profileB = profileStore.Create("B", "ru-YCUKEN");

        examAttemptStore.Add(new ExamAttemptResult(profileA.Id, ExamStage.Initial, DateTimeOffset.UtcNow, 200, 10, 150));
        examAttemptStore.Add(new ExamAttemptResult(profileB.Id, ExamStage.Initial, DateTimeOffset.UtcNow, 210, 20, 160));

        var resultsA = examAttemptStore.GetForProfile(profileA.Id);

        var onlyResult = Assert.Single(resultsA);
        Assert.Equal(ExamStage.Initial, onlyResult.Stage);
        Assert.Equal(200, onlyResult.TotalKeystrokes);
    }

    [Fact]
    public void ExamAttemptStore_RoundTrips_BothStages_ForSameProfile()
    {
        var profileStore = new SqliteUserProfileStore(_database);
        var examAttemptStore = new SqliteExamAttemptStore(_database);
        var profile = profileStore.Create("A", "ru-YCUKEN");

        examAttemptStore.Add(new ExamAttemptResult(profile.Id, ExamStage.Initial, DateTimeOffset.UtcNow.AddDays(-7), 200, 20, 100));
        examAttemptStore.Add(new ExamAttemptResult(profile.Id, ExamStage.Final, DateTimeOffset.UtcNow, 200, 4, 160));

        var results = examAttemptStore.GetForProfile(profile.Id);

        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => r.Stage == ExamStage.Initial && r.SpeedStrokesPerMinute == 100);
        Assert.Contains(results, r => r.Stage == ExamStage.Final && r.SpeedStrokesPerMinute == 160);
    }

    [Fact]
    public void TrainingMeasurementStore_RoundTrips_NewestFirst_OnlyForThatProfile()
    {
        var store = new SqliteTrainingMeasurementStore(_database);
        var profileA = Guid.NewGuid();
        var profileB = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        store.Add(new TrainingMeasurement(profileA, TrainingIndicator.Text, now.AddMinutes(-10), 60, 150, 3, 147));
        store.Add(new TrainingMeasurement(profileA, TrainingIndicator.Syllables101, now, 30, 90, 1, 178));
        store.Add(new TrainingMeasurement(profileB, TrainingIndicator.Text, now, 60, 100, 0, 100));

        var results = store.GetForProfile(profileA);

        Assert.Equal(2, results.Count);
        Assert.Equal(TrainingIndicator.Syllables101, results[0].Indicator);
        Assert.Equal(30, results[0].DurationSeconds);
        Assert.Equal(178, results[0].SpeedStrokesPerMinute);
        Assert.Equal(TrainingIndicator.Text, results[1].Indicator);
        Assert.Equal(3, results[1].IncorrectKeystrokes);
    }
}
