using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using PagaLume.Api.Domain;

namespace PagaLume.Api.Infrastructure.Database;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

        // Keeps the enum labels as written in C#: 'Deposit' instead of 'deposit'.
        var labels = new NpgsqlNullNameTranslator();

        return services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString, npgsql => npgsql
                .MapEnum<AccountType>("account_type", nameTranslator: labels)
                .MapEnum<TransactionType>("transaction_type", nameTranslator: labels))
            .UseSnakeCaseNamingConvention());
    }
}
