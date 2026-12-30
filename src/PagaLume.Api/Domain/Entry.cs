namespace PagaLume.Api.Domain;

public sealed class Entry : Entity
{
    public Guid TransactionId { get; }
    public Guid AccountId { get; }

    // In cents. Negative: money leaves the account. Positive: money enters it.
    public long Amount { get; }

    internal Entry(Guid transactionId, Guid accountId, long amount)
    {
        TransactionId = transactionId;
        AccountId = accountId;
        Amount = amount;
    }

}
