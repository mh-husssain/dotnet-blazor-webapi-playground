namespace webapi.Domain.Users;

public class User
{
    public Guid Id {get; private set; } = Guid.NewGuid();
    public string Username { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string Role { get; private set; } = "User";

    private User() { } // For EF Core

    public User (string username, string passwordHash, string role = "User")
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
    }
}