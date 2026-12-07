using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Content.En;
using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Стартовый экран приложения: выбор/создание/переименование/удаление локального профиля.
/// Если профиль ровно один — экран автоматически пропускается, и приложение сразу входит в него
/// (см. конструктор): не нужно каждый раз спрашивать, если пользователь один.
/// </summary>
public sealed partial class ProfileSelectionViewModel : ObservableObject
{
    private readonly IUserProfileStore _profileStore;
    private readonly ICurrentUserSession _session;
    private readonly INavigationService _navigationService;
    private readonly ILocalizationService _localization;

    [ObservableProperty]
    private string newProfileName = string.Empty;

    /// <summary>Раскладка для нового профиля: false = русская (по умолчанию), true = английская.</summary>
    [ObservableProperty]
    private bool newProfileUsesEnglishLayout;

    /// <summary>Ошибка валидации при создании профиля (пустое имя / имя уже занято).</summary>
    [ObservableProperty]
    private string createProfileError = string.Empty;

    public ProfileSelectionViewModel(
        IUserProfileStore profileStore,
        ICurrentUserSession session,
        INavigationService navigationService,
        ILocalizationService localization)
    {
        _profileStore = profileStore;
        _session = session;
        _navigationService = navigationService;
        _localization = localization;

        Reload();
    }

    public ObservableCollection<ProfileListItemViewModel> Profiles { get; } = [];

    private void Reload()
    {
        Profiles.Clear();
        foreach (var profile in _profileStore.GetAll())
        {
            Profiles.Add(new ProfileListItemViewModel(profile));
        }
    }

    [RelayCommand]
    private void CreateProfile()
    {
        var name = NewProfileName.Trim();
        if (name.Length == 0)
        {
            CreateProfileError = _localization.Get("Str_ProfileNameEmpty");
            return;
        }

        if (IsNameTaken(name, excludingProfileId: null))
        {
            CreateProfileError = _localization.Get("Str_ProfileNameTaken");
            return;
        }

        CreateProfileError = string.Empty;
        var layoutId = NewProfileUsesEnglishLayout ? EnglishKeyboardLayout.Id : RussianKeyboardLayout.Id;
        var created = _profileStore.Create(name, layoutId);
        NewProfileName = string.Empty;
        NewProfileUsesEnglishLayout = false;
        Reload();
        EnterProfile(Profiles.Single(p => p.Profile.Id == created.Id));
    }

    [RelayCommand]
    private void EnterProfile(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        _session.SetCurrentProfile(item.Profile);
        _navigationService.NavigateTo<HomeViewModel>();
    }

    [RelayCommand]
    private void BeginRename(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        ResetInlineStates();
        item.Name = item.Profile.Name;
        item.RenameError = string.Empty;
        item.IsEditing = true;
    }

    [RelayCommand]
    private void CancelRename(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        item.Name = item.Profile.Name;
        item.RenameError = string.Empty;
        item.IsEditing = false;
    }

    [RelayCommand]
    private void ConfirmRename(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var name = item.Name.Trim();
        if (name.Length == 0)
        {
            item.RenameError = _localization.Get("Str_ProfileNameEmpty");
            return;
        }

        if (IsNameTaken(name, excludingProfileId: item.Profile.Id))
        {
            item.RenameError = _localization.Get("Str_ProfileNameTaken");
            return;
        }

        _profileStore.Rename(item.Profile.Id, name);
        Reload();
    }

    [RelayCommand]
    private void BeginDeleteConfirm(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        ResetInlineStates();
        item.IsConfirmingDelete = true;
    }

    [RelayCommand]
    private void CancelDeleteConfirm(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        item.IsConfirmingDelete = false;
    }

    [RelayCommand]
    private void ConfirmDelete(ProfileListItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        _profileStore.Delete(item.Profile.Id);
        Reload();
    }

    private bool IsNameTaken(string name, Guid? excludingProfileId) =>
        _profileStore.GetAll().Any(p =>
            p.Id != excludingProfileId && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Сбрасывает режимы редактирования/подтверждения удаления у всех карточек — на экране одновременно активно не более одной такой карточки.</summary>
    private void ResetInlineStates()
    {
        foreach (var p in Profiles)
        {
            p.IsEditing = false;
            p.IsConfirmingDelete = false;
            p.RenameError = string.Empty;
        }
    }
}
