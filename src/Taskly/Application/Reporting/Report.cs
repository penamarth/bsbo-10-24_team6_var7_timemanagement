namespace Taskly.Application.Reporting;

public class Report
{
    public string EmployeeName { get; }
    public DateOnly From { get; }
    public DateOnly To { get; }
    public double TotalHours { get; }
    public List<ReportRow> Rows { get; }

    public Report(string employeeName, DateOnly from, DateOnly to, List<ReportRow> rows)
    {
        EmployeeName = employeeName;
        From = from;
        To = to;
        Rows = rows;
        TotalHours = rows.Sum(r => r.Hours);
    }
}
