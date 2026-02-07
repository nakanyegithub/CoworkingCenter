using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CoworkingCenter.Domain.Entities;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Infrastructure.Configurations
{
    public class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
    {
        public void Configure(EntityTypeBuilder<Workspace> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(w => w.Type)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(w => w.Capacity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(w => w.HourlyRate)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(w => w.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasDefaultValue(WorkspaceStatus.Active);
        }
    }
}