using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Taskly.Application.TimeTracking;
using Taskly.Domain.Tasks;
using Taskly.Domain.TimeTracking;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Presentation.ViewModels;

public class TimeTrackingViewModel : ViewModelBase
{
    private readonly TimeTrackingService _service;
    private readonly UserStorage _users;
    private TaskItem? _task;

    private DateOnly _date = DateOnly.FromDateTime(DateTime.Today);
    private string _hoursText = string.Empty;
    private ActivityType _selectedActivity = ActivityType.DEVELOPMENT;
    private TimeEntryRowViewModel? _selectedEntry;
    private string _errorMessage = string.Empty;
    private bool _canAddEntry;

    public TimeTrackingViewModel(TimeTrackingService service, UserStorage users)
    {
        _service = service;
        _users = users;

        AddEntryCommand = new RelayCommand(AddEntry);
        DeleteEntryCommand = new RelayCommand(DeleteEntry, () => SelectedEntry is not null);
    }

    public ObservableCollection<TimeEntryRowViewModel> Entries { get; } = new();
    public Array ActivityTypes => Enum.GetValues(typeof(ActivityType));

    public DateOnly Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    public string HoursText
    {
        get => _hoursText;
        set => SetProperty(ref _hoursText, value);
    }

    public ActivityType SelectedActivity
    {
        get => _selectedActivity;
        set => SetProperty(ref _selectedActivity, value);
    }

    public TimeEntryRowViewModel? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            if (SetProperty(ref _selectedEntry, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool CanAddEntry
    {
        get => _canAddEntry;
        private set => SetProperty(ref _canAddEntry, value);
    }

    public RelayCommand AddEntryCommand { get; }
    public RelayCommand DeleteEntryCommand { get; }

    public void Load(TaskItem? task)
    {
        using var _ = CallTrace.Enter($"TimeTrackingViewModel.Load({task?.Title ?? "null"})");
        _task = task;
        Entries.Clear();
        ErrorMessage = string.Empty;
        CanAddEntry = task?.CanLogTime() ?? false;

        if (task is null)
            return;

        foreach (var entry in _service.GetTimeEntries(task.Id))
        {
            var authorName = _users.GetUser(entry.AuthorId).Name;
            Entries.Add(new TimeEntryRowViewModel(entry, authorName));
        }
    }

    private void AddEntry()
    {
        using var _ = CallTrace.Enter("GUI → TimeTrackingViewModel.AddEntry");
        ErrorMessage = string.Empty;
        if (_task is null)
            return;

        if (!double.TryParse(HoursText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var hours))
        {
            ErrorMessage = "Введите корректное количество часов (число).";
            return;
        }

        try
        {
            _service.LogTime(_task.Id, Date, hours, SelectedActivity);
            HoursText = string.Empty;
            Load(_task);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            ErrorMessage = ex.Message;
        }
    }

    private void DeleteEntry()
    {
        using var _ = CallTrace.Enter("GUI → TimeTrackingViewModel.DeleteEntry");
        ErrorMessage = string.Empty;
        if (_task is null || SelectedEntry is null)
            return;

        try
        {
            _service.DeleteTimeEntry(_task.Id, SelectedEntry.Id);
            Load(_task);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            ErrorMessage = ex.Message;
        }
    }
}
