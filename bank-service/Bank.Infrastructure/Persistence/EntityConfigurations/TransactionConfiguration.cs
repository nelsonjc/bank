using Bank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Persistence.EntityConfigurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(x => x.Id).HasName("PK_Transaction");

            builder.Property(p => p.Id)
                .IsRequired()
                .HasColumnName("IdTransaction")
                .HasColumnType("uniqueidentifier")
                .ValueGeneratedOnAdd();

            // Tipo de transacción
            builder.Property(t => t.TransactionType)
                   .IsRequired()
                   .HasConversion<int>();

            // Valores decimales
            builder.Property(t => t.Value)
                   .HasPrecision(18, 4)
                   .IsRequired();

            builder.Property(t => t.Balance)
                   .HasPrecision(18, 4)
                   .IsRequired();

            // Relación con Account
            builder.HasOne(t => t.Account)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(t => t.IdAccount)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
