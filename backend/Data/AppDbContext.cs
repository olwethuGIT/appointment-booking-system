using backend.Entities;
using Microsoft.EntityFrameworkCore;
namespace backend.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Customer> Customer { get; set; }
    public DbSet<Branch> Branch { get; set; }
    public DbSet<Service> Service { get; set; }
    public DbSet<Appointment> Appointment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>().HasKey(customer => customer.CustomerId);
        modelBuilder.Entity<Branch>().HasKey(branch => branch.BranchId);
        modelBuilder.Entity<Service>().HasKey(service => service.ServiceId);

        modelBuilder.Entity<Appointment>(appointment =>
        {
            appointment.HasKey(a => a.AppointmentId);

            appointment.HasOne(a => a.Customer)
                .WithMany(customer => customer.Appointments)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            appointment.HasOne(a => a.Branch)
                .WithMany(branch => branch.Appointments)
                .HasForeignKey(a => a.BranchId)
                .OnDelete(DeleteBehavior.Cascade);

            appointment.HasOne(a => a.Service)
                .WithMany(service => service.Appointments)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
