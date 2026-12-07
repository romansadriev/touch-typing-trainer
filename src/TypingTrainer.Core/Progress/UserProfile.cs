namespace TypingTrainer.Core.Progress;

/// <summary>
/// Локальный профиль пользователя — прогресс и табель достижений у каждого профиля свои.
/// Хранится локально на диске (SQLite, TypingTrainer.Data), без сети/аккаунтов.
/// </summary>
public sealed record UserProfile(Guid Id, string Name, DateTimeOffset CreatedAt, string PreferredLayoutId);
