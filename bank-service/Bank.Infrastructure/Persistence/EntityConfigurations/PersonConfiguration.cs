using Bank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Infrastructure.Persistence.EntityConfigurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(x => x.Id).HasName("PK_Person");

            builder.Property(p => p.Id)
                .IsRequired()
                .HasColumnName("IdPerson")
                .HasColumnType("uniqueidentifier")
                .ValueGeneratedOnAdd();


            builder.Property(p => p.IdentificationNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(p => p.IdentificationNumber)
                .IsUnique()
                .HasDatabaseName("UX_Person_IdentificationNumber");

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Gender)
               .IsRequired()
               .HasConversion<int>();

            builder.Property(p => p.Address)
                .HasMaxLength(200);


            builder.Property(p => p.PhoneNumber)
                .HasMaxLength(20);
        }
    }
}
