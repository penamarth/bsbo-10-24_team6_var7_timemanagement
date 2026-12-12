namespace Taskly.Domain.Tasks;

public class DoneState : ITaskState
{
    public string Name => "Завершена";

    public void Activate(TaskItem task) =>
        throw new InvalidOperationException("Завершенное задание нельзя вернуть в работу.");

    public void Complete(TaskItem task) =>
        throw new InvalidOperationException("Задание уже завершено ранее.");

    public bool CanLogTime() => false;
}
