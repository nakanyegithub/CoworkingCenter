using CoworkingCenter.Domain.Entities;
using CoworkingCenter.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Reflection.Emit;

namespace CoworkingCenter.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<CompanyClient> CompanyClients { get; set; }
        public DbSet<IndividualClient> IndividualClients { get; set; }
        public DbSet<ContactPerson> ContactPersons { get; set; }
        public DbSet<Workspace> Workspaces { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<WorkspaceEquipment> WorkspaceEquipments { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<EventLog> EventLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ClientConfiguration());
            modelBuilder.ApplyConfiguration(new WorkspaceConfiguration());
            modelBuilder.ApplyConfiguration(new BookingConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new Infrastructure.Configurations.EventLogConfiguration());

            modelBuilder.Entity<WorkspaceEquipment>()
                .HasKey(we => new { we.WorkspaceId, we.EquipmentId });

            modelBuilder.Entity<WorkspaceEquipment>()
                .HasOne(we => we.Workspace)
                .WithMany(w => w.WorkspaceEquipments)
                .HasForeignKey(we => we.WorkspaceId);

            modelBuilder.Entity<WorkspaceEquipment>()
                .HasOne(we => we.Equipment)
                .WithMany(e => e.WorkspaceEquipments)
                .HasForeignKey(we => we.EquipmentId);
        }
    }
}