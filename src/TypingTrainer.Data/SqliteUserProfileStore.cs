using System.Globalization;
using Dapper;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.Data;

public sealed class SqliteUserProfileStore(AppDatabase database) : IUserProfileStore
{
    public IReadOnlyList<UserProfile> GetAll()
    {
        using var connection = database.OpenConnection();
        return connection.Query<UserProfileRow>("SELECT * FROM UserProfiles ORDER BY CreatedAt")
            .Select(MapToModel)
            .ToList();
    }

    public UserProfile Create(string name, string preferredLayoutId)
    {
        var profile = new UserProfile(Guid.NewGuid(), name, DateTimeOffset.UtcNow, preferredLayoutId);

        using var connection = database.OpenConnection();
        connection.Execute(
            "INSERT INTO UserProfiles (Id, Name, CreatedAt, PreferredLayoutId) VALUES (@Id, @Name, @CreatedAt, @PreferredLayoutId)",
            new
            {
                Id = profile.Id.ToString(),
                profile.Name,
                CreatedAt = profile.CreatedAt.ToString("O", CultureInfo.InvariantCulture),
                profile.PreferredLayoutId,
            });

        return profile;
    }

    public void Rename(Guid id, string newName)
    {
        using var connection = database.OpenConnection();
        connection.Execute(
            "UPDATE UserProfiles SET Name = @newName WHERE Id = @Id",
            new { newName, Id = id.ToString() });
    }

    public void Delete(Guid id)
    {
        using var connection = database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "DELETE FROM AchievementRecords WHERE UserProfileId = @Id",
            new { Id = id.ToString() },
            transaction);
        // Попытки экзаменов (см. IExamAttemptStore) тоже принадлежат профилю и обязаны уходить
        // вместе с ним — иначе после удаления профиля в базе остаются "висячие" строки, которые
        // достанутся новому профилю только при совпадении Guid (не случается), а на деле просто
        // копятся мусором и попадают в выгрузку/резервную копию уже удалённого пользователя.
        connection.Execute(
            "DELETE FROM ExamAttempts WHERE UserProfileId = @Id",
            new { Id = id.ToString() },
            transaction);
        // Замеры раздела тренировки — по той же причине.
        connection.Execute(
            "DELETE FROM TrainingMeasurements WHERE UserProfileId = @Id",
            new { Id = id.ToString() },
            transaction);
        connection.Execute(
            "DELETE FROM UserProfiles WHERE Id = @Id",
            new { Id = id.ToString() },
            transaction);

        transaction.Commit();
    }

    private static UserProfile MapToModel(UserProfileRow row) => new(
        Guid.Parse(row.Id),
        row.Name,
        DateTimeOffset.Parse(row.CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        row.PreferredLayoutId);

    private sealed class UserProfileRow
    {
        public string Id { get; init; } = "";
        public string Name { get; init; } = "";
        public string CreatedAt { get; init; } = "";
        public string PreferredLayoutId { get; init; } = "";
    }
}
