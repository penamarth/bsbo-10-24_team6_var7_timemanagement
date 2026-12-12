namespace Taskly.Application.Reporting;

public class WorkloadRow
{
    public string TaskTitle { get; }
    public string Status { get; }
    public Dictionary<DateOnly, double> HoursByDay { get; }
    public double TotalHours => HoursByDay.Values.Sum();

    public WorkloadRow(string taskTitle, string status, Dictionary<DateOnly, double> hoursByDay)
    {
        TaskTitle = taskTitle;
        Status = status;
        HoursByDay = hoursByDay;
    }
}
