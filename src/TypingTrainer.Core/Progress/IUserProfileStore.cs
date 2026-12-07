namespace TypingTrainer.Core.Progress;

/// <summary>
/// Хранилище локальных профилей пользователей (создание/переименование/удаление/список).
/// Удаление профиля должно каскадно удалять ВСЕ его записи — и в <see cref="IAchievementStore"/>
/// (попытки уроков), и в <see cref="IExamAttemptStore"/> (попытки экзаменов).
/// </summary>
public interface IUserProfileStore
{
    IReadOnlyList<UserProfile> GetAll();

    UserProfile Create(string name, string preferredLayoutId);

    void Rename(Guid id, string newName);

    void Delete(Guid id);
}
