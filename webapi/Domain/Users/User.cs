namespace webapi.Domain.Users;

public class User
{
    public Guid Id {get; private set; } = Guid.NewGuid();
    public string Username { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; } = UserRole.User;

    private User() { } // For EF Core

    public User (string username, string passwordHash, UserRole role = UserRole.User)
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
    }
}