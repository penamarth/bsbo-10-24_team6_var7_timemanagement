using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;

namespace Taskly.Infrastructure.Storage;

public class UserStorage
{
    private readonly List<User> _users = new();

    public User GetUser(Guid userId)
    {
        using var _ = CallTrace.Enter($"UserStorage.GetUser({userId})");
        return _users.FirstOrDefault(u => u.Id == userId)
            ?? throw new KeyNotFoundException("Пользователь не найден.");
    }

    public IReadOnlyList<User> GetEmployees()
    {
        using var _ = CallTrace.Enter("UserStorage.GetEmployees()");
        return _users.Where(u => u.Role == Role.EMPLOYEE).ToList();
    }

    public IReadOnlyList<User> GetAll() => _users.ToList();

    public User AddUser(string name, Role role)
    {
        var user = new User(Guid.NewGuid(), name, role);
        _users.Add(user);
        return user;
    }
}
