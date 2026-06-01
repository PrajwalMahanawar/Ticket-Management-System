using Microsoft.EntityFrameworkCore;
using TicketManagementSystem.Models;

namespace TicketManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.CreatedBy)
            .WithMany()
            .HasForeignKey(ticket => ticket.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.AssignedTo)
            .WithMany()
            .HasForeignKey(ticket => ticket.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser { Id = 1, Name = "Admin User", Email = "admin@example.com", Password = "admin123", Role = UserRole.Admin },
            new AppUser { Id = 2, Name = "Support Agent", Email = "agent@example.com", Password = "agent123", Role = UserRole.Agent },
            new AppUser { Id = 3, Name = "Regular User", Email = "user@example.com", Password = "user123", Role = UserRole.User });
    }
}
