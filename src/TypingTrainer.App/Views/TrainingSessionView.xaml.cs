using System.Windows.Controls;
using System.Windows.Input;
using TypingTrainer.App.ViewModels;

namespace TypingTrainer.App.Views;

public partial class TrainingSessionView : UserControl
{
    public TrainingSessionView()
    {
        InitializeComponent();
        Loaded += (_, _) => Focus();
        PreviewTextInput += OnPreviewTextInput;
    }

    private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (DataContext is TrainingSessionViewModel viewModel)
        {
            viewModel.HandleTextInput(e.Text);
        }

        e.Handled = true;
    }
}
