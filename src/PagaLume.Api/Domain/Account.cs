namespace PagaLume.Api.Domain;

public sealed class Account : TimestampedEntity
{
    public Guid? UserId { get; }
    public AccountType Type { get; }
    public long Balance { get; private set; }

    private Account(Guid? userId, AccountType type, DateTimeOffset createdAt) : base(createdAt)
    {
        UserId = userId;
        Type = type;
    }
}
