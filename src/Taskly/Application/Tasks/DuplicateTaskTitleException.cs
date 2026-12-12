namespace Taskly.Application.Tasks;

public class DuplicateTaskTitleException : Exception
{
    public DuplicateTaskTitleException(string title)
        : base($"Задача с названием «{title}» уже существует.")
    {
    }
}
