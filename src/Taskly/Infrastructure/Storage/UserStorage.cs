using Taskly.Domain.Users;

namespace Taskly.Infrastructure.Storage;

public class UserStorage
{
    private readonly List<User> _users = new();

    public User GetUser(Guid userId) =>
        _users.FirstOrDefault(u => u.Id == userId)
        ?? throw new KeyNotFoundException("Пользователь не найден.");

    public IReadOnlyList<User> GetEmployees() =>
        _users.Where(u => u.Role == Role.EMPLOYEE).ToList();

    public IReadOnlyList<User> GetAll() => _users.ToList();

    public User AddUser(string name, Role role)
    {
        var user = new User(Guid.NewGuid(), name, role);
        _users.Add(user);
        return user;
    }
}
