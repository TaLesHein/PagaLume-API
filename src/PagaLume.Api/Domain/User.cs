namespace PagaLume.Api.Domain;

public sealed class User : TimestampedEntity
{
    public string Name { get; private init; }
    public string Email { get; private init; }
    public string PasswordHash { get; private init; }

    public User(string name, string email, string passwordHash, DateTimeOffset createdAt) : base(createdAt)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
    }
}
