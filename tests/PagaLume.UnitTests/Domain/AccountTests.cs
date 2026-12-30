using PagaLume.Api.Domain;

namespace PagaLume.UnitTests.Domain;

public class AccountTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void User_account_opens_empty_and_with_an_owner()
    {
        var userId = Guid.NewGuid();

        var account = Account.OpenForUser(userId, Now);

        Assert.Equal(0, account.Balance);
        Assert.Equal(userId, account.UserId);
        Assert.Equal(AccountType.User, account.Type);
        Assert.Equal(Now, account.CreatedAt);
    }

    [Fact]
    public void System_account_opens_empty_and_without_an_owner()
    {
        var account = Account.OpenForSystem(Now);

        Assert.Equal(0, account.Balance);
        Assert.Null(account.UserId);
        Assert.Equal(AccountType.System, account.Type);
    }
}
