using System.Windows;
using Microsoft.Win32;
using Taskly.Presentation.ViewModels;

namespace Taskly.Presentation.Views;

public class DialogService : IDialogService
{
    public string[] OpenFiles()
    {
        var dialog = new OpenFileDialog
        {
            Multiselect = true,
            Filter = "Все файлы (*.*)|*.*"
        };
        return dialog.ShowDialog() == true ? dialog.FileNames : Array.Empty<string>();
    }

    public bool Confirm(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    public void ShowError(string message) =>
        MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

    public void ShowWarning(string message) =>
        MessageBox.Show(message, "Недостаточно прав", MessageBoxButton.OK, MessageBoxImage.Warning);

    public void ShowCreateTaskDialog(CreateTaskViewModel viewModel)
    {
        var window = new CreateTaskWindow(viewModel)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }
}
