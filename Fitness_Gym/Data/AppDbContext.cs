using Fitness_Gym.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<MembershipType> MembershipTypes { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<ScheduleSlot> ScheduleSlots { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<User> Users { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Запрещаем создавать два одинаковых слота для одного тренера
        modelBuilder.Entity<ScheduleSlot>()
            .HasIndex(s => new { s.TrainerCode, s.SlotDate, s.StartTime })
            .IsUnique();
    }
}
