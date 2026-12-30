namespace PagaLume.Api.Domain;

public sealed class Transaction : TimestampedEntity
{
    public TransactionType Type { get; private init; }

    private readonly List<Entry> _entries = [];
    public IReadOnlyList<Entry> Entries => _entries.AsReadOnly();

    private Transaction(TransactionType type, DateTimeOffset createdAt) : base(createdAt)
    {
        Type = type;
    }


    public static Transaction Deposit(Account systemAccount, Account userAccount, long amount, DateTimeOffset createdAt)
    {
        if (amount <= 0) throw new DomainException(DomainErrors.InvalidAmount, "The amount must be greater than zero.");

        var transaction = new Transaction(TransactionType.Deposit, createdAt);

        transaction.AddEntry(systemAccount, -amount);
        transaction.AddEntry(userAccount, amount);

        return transaction;
    }

    public static Transaction Transfer(Account sender, Account recipient, long amount, DateTimeOffset createdAt)
    {
        if (amount <= 0) throw new DomainException(DomainErrors.InvalidAmount, "The amount must be greater than zero.");

        if (sender.Id == recipient.Id) throw new DomainException(DomainErrors.SameAccount, "You cannot transfer to your own account.");

        var transaction = new Transaction(TransactionType.Transfer, createdAt);

        transaction.AddEntry(sender, -amount);
        transaction.AddEntry(recipient, amount);

        return transaction;
    }

    // Changes the balance and records the entry together, so they never diverge.
    private void AddEntry(Account account, long amount)
    {
        account.Apply(amount);
        _entries.Add(new Entry(Id, account.Id, amount));
    }
}
