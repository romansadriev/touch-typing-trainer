using System.Media;

namespace TypingTrainer.App.Services;

/// <summary>
/// Системный звук "Asterisk" (обычный уведомительный сигнал Windows) — сознательно не Hand/Exclamation
/// (это "критическая ошибка"/"предупреждение", слишком резко для рядовой опечатки при печати).
/// Использует встроенный звук ОС вместо своего аудиофайла: не нужно тащить бинарный ассет, и звук
/// уже уважает системную громкость/тему звуков пользователя.
/// </summary>
public sealed class ErrorSoundPlayer : IErrorSoundPlayer
{
    public void Play() => SystemSounds.Asterisk.Play();
}
