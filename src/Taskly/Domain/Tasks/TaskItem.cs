namespace Taskly.Domain.Tasks;

public class TaskItem
{
    private ITaskState _state;
    private readonly List<Attachment> _attachments = new();

    public Guid Id { get; }
    public string Title { get; }
    public string Description { get; private set; }
    public DateTime Deadline { get; }
    public Guid CreatorId { get; }
    public Guid AssigneeId { get; }
    public ITaskState State => _state;
    public string Status => _state.Name;
    public IReadOnlyList<Attachment> Attachments => _attachments;

    public TaskItem(string title, string description, DateTime deadline, Guid creatorId, Guid assigneeId)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Deadline = deadline;
        CreatorId = creatorId;
        AssigneeId = assigneeId;
        _state = new ProposedState();
    }

    public void Activate() => _state.Activate(this);

    public void Complete() => _state.Complete(this);

    internal void SetState(ITaskState state) => _state = state;

    public bool CanLogTime() => _state.CanLogTime();

    public void EditDescription(string text) => Description = text;

    public void AddAttachment(Attachment a) => _attachments.Add(a);
}
