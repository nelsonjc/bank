using Bank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Persistence.EntityConfigurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(x => x.Id).HasName("PK_Account");

            builder.Property(p => p.Id)
                .IsRequired()
                .HasColumnName("IdAccount")
                .HasColumnType("uniqueidentifier")
                .ValueGeneratedOnAdd();

            builder.HasIndex(p => p.Number)
                .IsUnique()
                .HasDatabaseName("UX_Account_Number");

            // Relación uno-a-muchos con Customer
            builder.HasOne(a => a.Customer)
                   .WithMany(c => c.Accounts)
                   .HasForeignKey(a => a.IdCustomer)
                   .OnDelete(DeleteBehavior.Restrict);

            // Precisión decimal
            builder.Property(a => a.OpeningBalance)
                   .HasPrecision(18, 4);

        }
    }
}
