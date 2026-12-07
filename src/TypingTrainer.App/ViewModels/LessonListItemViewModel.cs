using TypingTrainer.Core.Content;

namespace TypingTrainer.App.ViewModels;

/// <summary>Урок + статус прохождения текущим профилем (для визуального прогресса в списке уроков).</summary>
public sealed class LessonListItemViewModel
{
    public required Lesson Lesson { get; init; }

    /// <summary>Title/Goal на языке ТЕКУЩЕГО интерфейса — не обязательно родном для урока (см. HomeViewModel, Lesson.TitleTranslation).</summary>
    public required string DisplayTitle { get; init; }

    public required string DisplayGoal { get; init; }

    /// <summary>Есть хотя бы одна ПРОЙДЕННАЯ попытка (см. LessonAttemptResult.IsPassed), не просто попытка.</summary>
    public required bool IsCompleted { get; init; }

    public required bool IsNext { get; init; }

    /// <summary>Нельзя начать, пока не пройден самый ранний непройденный урок (см. HomeViewModel).</summary>
    public required bool IsLocked { get; init; }

    public bool CanStart => !IsLocked;

    /// <summary>Почему урок заблокирован — null, если не заблокирован.</summary>
    public string? LockedReasonText { get; init; }
}
