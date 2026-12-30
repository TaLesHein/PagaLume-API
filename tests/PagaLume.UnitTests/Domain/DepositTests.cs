using PagaLume.Api.Domain;

namespace PagaLume.UnitTests.Domain;

public class DepositTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 10, 0, 0, TimeSpan.Zero);

    private readonly Account _outsideWorld = Account.OpenForSystem(Now);
    private readonly Account _ana = Account.OpenForUser(Guid.NewGuid(), Now);

    [Fact]
    public void Records_type_and_date()
    {
        var deposit = Transaction.Deposit(_outsideWorld, _ana, 100_00, Now);

        Assert.Equal(TransactionType.Deposit, deposit.Type);
        Assert.Equal(Now, deposit.CreatedAt);
    }

    [Fact]
    public void Moves_money_from_the_system_account_to_the_user()
    {
        var deposit = Transaction.Deposit(_outsideWorld, _ana, 100_00, Now);

        Assert.Equal(2, deposit.Entries.Count);
        Assert.Equal(-100_00, deposit.Entries.Single(e => e.AccountId == _outsideWorld.Id).Amount);
        Assert.Equal(100_00, deposit.Entries.Single(e => e.AccountId == _ana.Id).Amount);
        Assert.Equal(0, deposit.Entries.Sum(e => e.Amount));
        Assert.All(deposit.Entries, e => Assert.Equal(deposit.Id, e.TransactionId));
    }

    [Fact]
    public void Updates_both_balances()
    {
        Transaction.Deposit(_outsideWorld, _ana, 100_00, Now);

        Assert.Equal(100_00, _ana.Balance);
        Assert.Equal(-100_00, _outsideWorld.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Rejects_amount_that_is_not_positive(long amount)
    {
        var error = Assert.Throws<DomainException>(() => Transaction.Deposit(_outsideWorld, _ana, amount, Now));

        Assert.Equal(DomainErrors.InvalidAmount, error.Code);
        Assert.Equal(0, _ana.Balance);
        Assert.Equal(0, _outsideWorld.Balance);
    }
}
