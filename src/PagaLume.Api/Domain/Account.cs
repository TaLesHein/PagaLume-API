namespace PagaLume.Api.Domain;

public sealed class Account : TimestampedEntity
{
    public Guid? UserId { get; private init; }
    public AccountType Type { get; private init; }
    public long Balance { get; private set; }

    private Account(Guid? userId, AccountType type, DateTimeOffset createdAt) : base(createdAt)
    {
        UserId = userId;
        Type = type;
    }

    public static Account OpenForUser(Guid userId, DateTimeOffset createdAt) =>
        new(userId, AccountType.User, createdAt);

    public static Account OpenForSystem(DateTimeOffset createdAt) => 
        new(null, AccountType.System, createdAt);

    // Called only by Transaction, so the balance never changes without an entry.
    internal void Apply(long amount)
    {
        var newBalance = checked(Balance + amount);

        if (Type == AccountType.User && newBalance < 0)
            throw new DomainException(DomainErrors.InsufficientBalance, "The account does not have enough balance.");

        Balance = newBalance;
    }
}
