namespace Taskly.Application.Reporting;

public class ReportRow
{
    public string TaskTitle { get; }
    public double Hours { get; }

    public ReportRow(string taskTitle, double hours)
    {
        TaskTitle = taskTitle;
        Hours = hours;
    }
}
