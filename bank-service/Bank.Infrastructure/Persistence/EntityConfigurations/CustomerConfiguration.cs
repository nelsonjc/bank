using Bank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Persistence.EntityConfigurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(x => x.Id).HasName("PK_Customer");

            builder.Property(p => p.Id)
                .IsRequired()
                .HasColumnName("IdCustomer")
                .HasColumnType("uniqueidentifier")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Password)
                .IsRequired()
               .HasMaxLength(200);

            builder.Property(c => c.State).IsRequired();

            // Relación uno-a-uno con Person
            builder.HasOne(c => c.Person)
                .WithOne()
                .HasForeignKey<Customer>(c => c.IdPerson)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación uno-a-muchos con Accounts
            builder.HasMany(c => c.Accounts)
                   .WithOne(a => a.Customer)
                   .HasForeignKey(a => a.IdCustomer)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
