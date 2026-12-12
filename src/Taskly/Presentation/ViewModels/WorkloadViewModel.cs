using System.Collections.ObjectModel;
using System.Windows.Media;
using Taskly.Application.Reporting;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Presentation.ViewModels;

public class WorkloadViewModel : ViewModelBase
{
    private readonly WorkloadService _service;

    private User? _selectedEmployee;
    private DateOnly _weekStart = GetMonday(DateOnly.FromDateTime(DateTime.Today));
    private string _errorMessage = string.Empty;
    private string _emptyMessage = string.Empty;

    public WorkloadViewModel(WorkloadService service, UserStorage users)
    {
        _service = service;

        foreach (var employee in users.GetEmployees())
            Employees.Add(employee);

        _selectedEmployee = Employees.FirstOrDefault();

        RefreshCommand = new RelayCommand(LoadWorkload);
        LoadWorkload();
    }

    public ObservableCollection<User> Employees { get; } = new();
    public ObservableCollection<WorkloadRow> Rows { get; } = new();
    public ObservableCollection<DayWorkloadItem> ChartData { get; } = new();

    public User? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            if (SetProperty(ref _selectedEmployee, value))
                LoadWorkload();
        }
    }

    public DateOnly WeekStart
    {
        get => _weekStart;
        set
        {
            if (SetProperty(ref _weekStart, value))
                LoadWorkload();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public string EmptyMessage
    {
        get => _emptyMessage;
        private set => SetProperty(ref _emptyMessage, value);
    }

    public RelayCommand RefreshCommand { get; }

    private void LoadWorkload()
    {
        using var _ = CallTrace.Enter($"GUI → WorkloadViewModel.LoadWorkload({SelectedEmployee?.Name}, {WeekStart:dd.MM.yyyy})");
        Rows.Clear();
        ChartData.Clear();
        ErrorMessage = string.Empty;
        EmptyMessage = string.Empty;

        if (SelectedEmployee is null)
            return;

        try
        {
            var rows = _service.GetWorkload(SelectedEmployee.Id, WeekStart);
            foreach (var row in rows)
                Rows.Add(row);

            var dayNames = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            var maxHours = Math.Max(8.0, rows.SelectMany(r => r.HoursByDay.Values).DefaultIfEmpty(0).Max());

            for (var i = 0; i < 7; i++)
            {
                var day = WeekStart.AddDays(i);
                var total = rows.Sum(r => r.HoursByDay.TryGetValue(day, out var h) ? h : 0);
                var isOvertime = total > 8.0;

                ChartData.Add(new DayWorkloadItem(
                    $"{dayNames[i]} {day:dd.MM}",
                    total,
                    Math.Max(4, total / maxHours * 160),
                    isOvertime ? Brushes.IndianRed : Brushes.SteelBlue));
            }

            if (Rows.Count == 0)
                EmptyMessage = "Нет данных об активности сотрудника за выбранный период.";
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            ErrorMessage = ex.Message;
        }
    }

    private static DateOnly GetMonday(DateOnly date)
    {
        var diff = ((int)date.DayOfWeek + 6) % 7;
        return date.AddDays(-diff);
    }
}

public record DayWorkloadItem(string Label, double Hours, double BarHeight, Brush BarBrush)
{
    public string Tooltip => $"{Label}: {Hours:0.##} ч";
}
