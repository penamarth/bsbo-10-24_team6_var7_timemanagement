using System.Collections.ObjectModel;
using Taskly.Domain.Users;
using Taskly.Infrastructure;

namespace Taskly.Presentation.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly CompositionRoot _root;
    private readonly IDialogService _dialogs;
    private User? _selectedUser;
    private ViewModelBase? _currentViewModel;

    public MainViewModel(CompositionRoot root, IDialogService dialogs)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(dialogs);

        _root = root;
        _dialogs = dialogs;

        foreach (var user in root.Users.GetAll())
            Users.Add(user);

        ShowMyTasksCommand = new RelayCommand(() => CurrentViewModel = CreateTasksViewModel(_dialogs, showCreated: false));
        ShowCreatedTasksCommand = new RelayCommand(() => CurrentViewModel = CreateTasksViewModel(_dialogs, showCreated: true), () => IsManager);
        ShowWorkloadCommand = new RelayCommand(() => CurrentViewModel = new WorkloadViewModel(_root.Workload, _root.Users), () => IsManager);
        ShowReportsCommand = new RelayCommand(() => CurrentViewModel = new ReportsViewModel(_root.Reports, _root.Users), () => IsManager);

        _selectedUser = Users.FirstOrDefault();
        if (_selectedUser is not null)
            _root.Session.Login(_selectedUser.Id);

        CurrentViewModel = CreateTasksViewModel(_dialogs, showCreated: false);
    }

    public ObservableCollection<User> Users { get; } = new();

    public User? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (SetProperty(ref _selectedUser, value) && value is not null)
            {
                _root.Session.Login(value.Id);
                OnPropertyChanged(nameof(IsManager));
                OnPropertyChanged(nameof(RoleText));
                CurrentViewModel = CreateTasksViewModelForCurrentUser();
            }
        }
    }

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public bool IsManager => SelectedUser?.Role == Role.MANAGER;
    public string RoleText => IsManager ? "Роль: Руководитель" : "Роль: Сотрудник";

    public RelayCommand ShowMyTasksCommand { get; }
    public RelayCommand ShowCreatedTasksCommand { get; }
    public RelayCommand ShowWorkloadCommand { get; }
    public RelayCommand ShowReportsCommand { get; }

    private TasksViewModel CreateTasksViewModel(IDialogService dialogs, bool showCreated) =>
        new(_root.Tasks, _root.TimeTracking, _root.Users, dialogs, showCreated);

    private ViewModelBase CreateTasksViewModelForCurrentUser() =>
        CreateTasksViewModel(_dialogs, showCreated: false);
}
