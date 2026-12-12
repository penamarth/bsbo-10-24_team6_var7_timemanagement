using System.Windows;
using Taskly.Presentation.ViewModels;

namespace Taskly.Presentation.Views;

public partial class CreateTaskWindow : Window
{
    public CreateTaskWindow(CreateTaskViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.RequestClose = CloseWithResult;
    }

    private void RemoveSelectedFile_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is CreateTaskViewModel vm && FilesListBox.SelectedItem is string file)
            vm.Files.Remove(file);
    }

    private void CloseWithResult(bool success)
    {
        DialogResult = success;
        Close();
    }
}
