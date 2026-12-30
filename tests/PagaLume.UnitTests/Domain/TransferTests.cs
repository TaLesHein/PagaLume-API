using PagaLume.Api.Domain;

namespace PagaLume.UnitTests.Domain;

public class TransferTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 10, 0, 0, TimeSpan.Zero);

    private readonly Account _outsideWorld = Account.OpenForSystem(Now);
    private readonly Account _ana = Account.OpenForUser(Guid.NewGuid(), Now);
    private readonly Account _bruno = Account.OpenForUser(Guid.NewGuid(), Now);

    [Fact]
    public void Records_type_and_date()
    {
        DepositToAna(100_00);

        var transfer = Transaction.Transfer(_ana, _bruno, 30_00, Now);

        Assert.Equal(TransactionType.Transfer, transfer.Type);
        Assert.Equal(Now, transfer.CreatedAt);
    }

    [Fact]
    public void Moves_money_from_sender_to_recipient()
    {
        DepositToAna(100_00);

        var transfer = Transaction.Transfer(_ana, _bruno, 30_00, Now);

        Assert.Equal(2, transfer.Entries.Count);
        Assert.Equal(-30_00, transfer.Entries.Single(e => e.AccountId == _ana.Id).Amount);
        Assert.Equal(30_00, transfer.Entries.Single(e => e.AccountId == _bruno.Id).Amount);
        Assert.Equal(0, transfer.Entries.Sum(e => e.Amount));
        Assert.All(transfer.Entries, e => Assert.Equal(transfer.Id, e.TransactionId));
    }

    [Fact]
    public void Updates_both_balances()
    {
        DepositToAna(100_00);

        Transaction.Transfer(_ana, _bruno, 30_00, Now);

        Assert.Equal(70_00, _ana.Balance);
        Assert.Equal(30_00, _bruno.Balance);
    }

    [Fact]
    public void Allows_sending_the_whole_balance()
    {
        DepositToAna(100_00);

        Transaction.Transfer(_ana, _bruno, 100_00, Now);

        Assert.Equal(0, _ana.Balance);
        Assert.Equal(100_00, _bruno.Balance);
    }

    [Fact]
    public void Rejects_insufficient_balance_and_changes_nothing()
    {
        DepositToAna(100_00);

        var error = Assert.Throws<DomainException>(() => Transaction.Transfer(_ana, _bruno, 100_01, Now));

        Assert.Equal(DomainErrors.InsufficientBalance, error.Code);
        Assert.Equal(100_00, _ana.Balance);
        Assert.Equal(0, _bruno.Balance);
    }

    [Fact]
    public void Rejects_transfer_to_the_same_account()
    {
        DepositToAna(100_00);

        var error = Assert.Throws<DomainException>(() => Transaction.Transfer(_ana, _ana, 30_00, Now));

        Assert.Equal(DomainErrors.SameAccount, error.Code);
        Assert.Equal(100_00, _ana.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Rejects_amount_that_is_not_positive(long amount)
    {
        DepositToAna(100_00);

        var error = Assert.Throws<DomainException>(() => Transaction.Transfer(_ana, _bruno, amount, Now));

        Assert.Equal(DomainErrors.InvalidAmount, error.Code);
        Assert.Equal(100_00, _ana.Balance);
        Assert.Equal(0, _bruno.Balance);
    }

    [Fact]
    public void Balances_always_match_the_sum_of_the_entries()
    {
        Transaction[] history =
        [
            Transaction.Deposit(_outsideWorld, _ana, 50_00, Now),
            Transaction.Transfer(_ana, _bruno, 20_00, Now),
            Transaction.Transfer(_bruno, _ana, 5_00, Now)
        ];

        Assert.Equal(35_00, _ana.Balance);
        Assert.Equal(15_00, _bruno.Balance);
        Assert.Equal(-50_00, _outsideWorld.Balance);

        foreach (var account in new[] { _outsideWorld, _ana, _bruno })
        {
            var sumOfEntries = history
                .SelectMany(t => t.Entries)
                .Where(e => e.AccountId == account.Id)
                .Sum(e => e.Amount);

            Assert.Equal(sumOfEntries, account.Balance);
        }
    }

    private void DepositToAna(long amount) => Transaction.Deposit(_outsideWorld, _ana, amount, Now);
}
