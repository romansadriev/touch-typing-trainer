using CommunityToolkit.Mvvm.ComponentModel;
using TypingTrainer.Content.En;
using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>Обёртка над UserProfile для редактируемого списка профилей (имя можно переименовывать в UI).</summary>
public sealed partial class ProfileListItemViewModel(UserProfile profile) : ObservableObject
{
    public UserProfile Profile { get; } = profile;

    [ObservableProperty]
    private string name = profile.Name;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNormal))]
    private bool isEditing;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNormal))]
    private bool isConfirmingDelete;

    /// <summary>Ошибка валидации имени при переименовании (пустое имя / имя уже занято).</summary>
    [ObservableProperty]
    private string renameError = string.Empty;

    /// <summary>Карточка не в режиме переименования и не в режиме подтверждения удаления — все три состояния взаимоисключающие.</summary>
    public bool IsNormal => !IsEditing && !IsConfirmingDelete;

    public string LayoutLabel => Profile.PreferredLayoutId == EnglishKeyboardLayout.Id ? "EN" : "RU";
}
