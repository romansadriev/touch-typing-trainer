using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TypingTrainer.App.ViewModels;

namespace TypingTrainer.App.Views;

/// <summary>
/// Захватывает клавиатурный ввод напрямую (PreviewTextInput) и передаёт его во вьюмодель.
/// По методике backspace/посимвольная коррекция не поддерживаются намеренно (см. LessonViewModel).
/// </summary>
public partial class LessonView : UserControl
{
    public LessonView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            if (DataContext is LessonViewModel { TipsHidden: true })
            {
                SetTipsExpanded(false);
            }

            Focus();
        };
        PreviewTextInput += OnPreviewTextInput;
    }

    private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (DataContext is LessonViewModel viewModel)
        {
            viewModel.HandleTextInput(e.Text);
        }

        e.Handled = true;
    }

    private void OnToggleTips(object sender, RoutedEventArgs e)
    {
        var expand = TipsPanel.Visibility != Visibility.Visible;
        SetTipsExpanded(expand);

        if (DataContext is LessonViewModel viewModel)
        {
            viewModel.SetTipsHidden(!expand);
        }
    }

    private void SetTipsExpanded(bool expand)
    {
        TipsPanel.Visibility = expand ? Visibility.Visible : Visibility.Collapsed;

        // SetResourceReference, а не готовая строка из TryFindResource: подпись должна остаться
        // динамической (как заданный в XAML DynamicResource), иначе после первого же клика она
        // перестаёт следовать переключателю языка и застывает на языке момента нажатия.
        TipsToggleButton.SetResourceReference(ContentProperty, expand ? "Str_HideTips" : "Str_ShowTips");
    }
}
