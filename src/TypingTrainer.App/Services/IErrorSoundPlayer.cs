namespace TypingTrainer.App.Services;

/// <summary>Мягкий звук-уведомление при опечатке (не "критическая ошибка Windows").</summary>
public interface IErrorSoundPlayer
{
    void Play();
}
