namespace Taskly.Domain.Users;

public class User
{
    public Guid Id { get; }
    public string Name { get; }
    public Role Role { get; }

    public User(Guid id, string name, Role role)
    {
        Id = id;
        Name = name;
        Role = role;
    }

    public override string ToString() => Name;
}
