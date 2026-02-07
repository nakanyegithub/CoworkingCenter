using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CoworkingCenter.Domain.Entities;

namespace CoworkingCenter.Infrastructure.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.RegistrationDate)
                .IsRequired();

            builder.HasDiscriminator<string>("ClientType")
                .HasValue<CompanyClient>("Company")
                .HasValue<IndividualClient>("Individual");
        }
    }
}