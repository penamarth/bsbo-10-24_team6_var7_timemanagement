using Taskly.Domain.Users;
using Taskly.Infrastructure.Storage;

namespace Taskly.Application.Users;

public class SessionService
{
    private readonly UserStorage _userStorage;

    public User? CurrentUser { get; private set; }

    public SessionService(UserStorage userStorage)
    {
        _userStorage = userStorage;
    }

    public void Login(Guid userId)
    {
        CurrentUser = _userStorage.GetUser(userId);
    }

    public User GetCurrentUser() =>
        CurrentUser ?? throw new InvalidOperationException("Пользователь не вошел в систему.");

    public User RequireRole(Role role)
    {
        var user = GetCurrentUser();
        if (user.Role != role)
            throw new UnauthorizedAccessException($"Требуется роль {role}.");
        return user;
    }
}
