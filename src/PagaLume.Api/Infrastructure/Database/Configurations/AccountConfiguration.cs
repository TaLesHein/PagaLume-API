using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PagaLume.Api.Domain;

namespace PagaLume.Api.Infrastructure.Database.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.Property(a => a.Id).ValueGeneratedNever();

        // One-to-one: also creates the unique index on user_id.
        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<Account>(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "ck_accounts_user_balance_not_negative",
                "type = 'System' OR balance >= 0");

            table.HasCheckConstraint(
                "ck_accounts_owner_matches_type",
                "(type = 'User' AND user_id IS NOT NULL) OR (type = 'System' AND user_id IS NULL)");
        });
    }
}
