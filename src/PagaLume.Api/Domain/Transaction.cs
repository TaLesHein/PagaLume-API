namespace PagaLume.Api.Domain;

public sealed class Transaction : TimestampedEntity
{
    public TransactionType Type { get; }

    private readonly List<Entry> _entries = [];
    public IReadOnlyList<Entry> Entries => _entries.AsReadOnly();

    private Transaction(TransactionType type, DateTimeOffset createdAt) : base(createdAt)
    {
        Type = type;
    }
}
