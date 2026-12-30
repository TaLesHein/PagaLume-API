namespace PagaLume.Api.Domain;

public sealed class Entry : Entity
{
    public Guid TransactionId { get; private init; }
    public Guid AccountId { get; private init; }

    // In cents. Negative: money leaves the account. Positive: money enters it.
    public long Amount { get; private init; }

    internal Entry(Guid transactionId, Guid accountId, long amount)
    {
        TransactionId = transactionId;
        AccountId = accountId;
        Amount = amount;
    }

}
