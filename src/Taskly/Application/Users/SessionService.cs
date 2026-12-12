using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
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
        using var _ = CallTrace.Enter($"SessionService.Login({userId})");
        CurrentUser = _userStorage.GetUser(userId);
    }

    public User GetCurrentUser()
    {
        using var _ = CallTrace.Enter("SessionService.GetCurrentUser()");
        if (CurrentUser is null)
        {
            var ex = new InvalidOperationException("Пользователь не вошел в систему.");
            CallTrace.Error(ex);
            throw ex;
        }
        return CurrentUser;
    }

    public User RequireRole(Role role)
    {
        using var _ = CallTrace.Enter($"SessionService.RequireRole({role})");
        var user = GetCurrentUser();
        if (user.Role != role)
        {
            var ex = new UnauthorizedAccessException($"Операция доступна только для роли {role}. Текущая роль: {user.Role}.");
            CallTrace.Error(ex);
            throw ex;
        }
        return user;
    }

    public User RequireSelfOrManager(Guid authorId)
    {
        using var _ = CallTrace.Enter($"SessionService.RequireSelfOrManager({authorId})");
        var user = GetCurrentUser();
        if (user.Id != authorId && user.Role != Role.MANAGER)
        {
            var ex = new UnauthorizedAccessException("Операция доступна только автору записи или руководителю.");
            CallTrace.Error(ex);
            throw ex;
        }
        return user;
    }
}
