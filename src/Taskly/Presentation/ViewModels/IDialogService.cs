namespace Taskly.Presentation.ViewModels;

public interface IDialogService
{
    string[] OpenFiles();
    bool Confirm(string message, string title);
    void ShowError(string message);
    void ShowWarning(string message);
    void ShowCreateTaskDialog(CreateTaskViewModel viewModel);
}
