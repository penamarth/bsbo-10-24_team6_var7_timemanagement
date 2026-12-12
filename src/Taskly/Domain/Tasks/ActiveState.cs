namespace Taskly.Domain.Tasks;

public class ActiveState : ITaskState
{
    public string Name => "В работе";

    public void Activate(TaskItem task)
    {
    }

    public void Complete(TaskItem task) => task.SetState(new DoneState());

    public bool CanLogTime() => true;
}
