using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.Services;

/// <summary>Какой локальный профиль сейчас активен в этом запуске приложения.</summary>
public interface ICurrentUserSession
{
    UserProfile? CurrentProfile { get; }

    void SetCurrentProfile(UserProfile profile);
}
