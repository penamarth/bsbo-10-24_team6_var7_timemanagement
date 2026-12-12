namespace Taskly.Domain.Tasks;

public class ProposedState : ITaskState
{
    public string Name => "Предложена";

    public void Activate(TaskItem task) => task.SetState(new ActiveState());

    public void Complete(TaskItem task) =>
        throw new InvalidOperationException("Нельзя завершить задание, не начав его выполнение.");

    public bool CanLogTime() => false;
}
