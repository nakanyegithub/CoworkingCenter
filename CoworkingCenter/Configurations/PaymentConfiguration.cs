using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CoworkingCenter.Domain.Entities;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Infrastructure.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Method)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(p => p.PaymentDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasDefaultValue(PaymentStatus.Pending);

            builder.HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}