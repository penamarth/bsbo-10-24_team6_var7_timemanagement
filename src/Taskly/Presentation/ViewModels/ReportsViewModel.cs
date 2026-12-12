using System.Collections.ObjectModel;
using Taskly.Application.Reporting;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Presentation.ViewModels;

public class ReportsViewModel : ViewModelBase
{
    private readonly ReportService _service;

    private DateOnly _from = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateOnly _to = DateOnly.FromDateTime(DateTime.Today);
    private User? _selectedEmployee;
    private string _summaryText = string.Empty;
    private string _errorMessage = string.Empty;

    public ReportsViewModel(ReportService service, UserStorage users)
    {
        _service = service;

        Employees.Add(new User(Guid.Empty, "Все сотрудники", Role.MANAGER));
        foreach (var employee in users.GetEmployees())
            Employees.Add(employee);

        _selectedEmployee = Employees[0];

        GenerateCommand = new RelayCommand(Generate);
        Generate();
    }

    public ObservableCollection<User> Employees { get; } = new();
    public ObservableCollection<ReportRow> Rows { get; } = new();

    public DateOnly From
    {
        get => _from;
        set => SetProperty(ref _from, value);
    }

    public DateOnly To
    {
        get => _to;
        set => SetProperty(ref _to, value);
    }

    public User? SelectedEmployee
    {
        get => _selectedEmployee;
        set => SetProperty(ref _selectedEmployee, value);
    }

    public string SummaryText
    {
        get => _summaryText;
        private set => SetProperty(ref _summaryText, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public RelayCommand GenerateCommand { get; }

    private void Generate()
    {
        using var _ = CallTrace.Enter($"GUI → ReportsViewModel.Generate({From:dd.MM.yyyy}–{To:dd.MM.yyyy}, {SelectedEmployee?.Name})");
        Rows.Clear();
        ErrorMessage = string.Empty;

        try
        {
            Guid? employeeId = SelectedEmployee is null || SelectedEmployee.Id == Guid.Empty
                ? null
                : SelectedEmployee.Id;

            var report = _service.Generate(From, To, employeeId);
            foreach (var row in report.Rows)
                Rows.Add(row);

            SummaryText = $"{report.EmployeeName} | {report.From:dd.MM.yyyy} – {report.To:dd.MM.yyyy} | Итого: {report.TotalHours:0.##} ч";
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            SummaryText = string.Empty;
            ErrorMessage = ex.Message;
        }
    }
}
