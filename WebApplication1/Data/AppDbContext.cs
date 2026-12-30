using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Guest> guests { get; set; }
        public DbSet<Room> rooms { get; set; }
        public DbSet<Staff> staffs { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<GuestStaff> guestStaffs { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasIndex(r => r.RoomNumber).IsUnique();
            modelBuilder.Entity<GuestStaff>()
                .HasIndex(gs => new { gs.GuestId, gs.StaffId }).IsUnique();

            modelBuilder.Entity<GuestStaff>()
                .HasOne(gs => gs.Guest)
                .WithMany(g => g.GuestStaffs)
                .HasForeignKey(gs => gs.GuestId);

            modelBuilder.Entity<GuestStaff>()
                .HasOne(gs => gs.Staff)
                .WithMany(s => s.GuestStaffs)
                .HasForeignKey(gs => gs.StaffId);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.Guest)
                .WithOne(g => g.room)
                .HasForeignKey<Room>(r => r.GuestId);

            modelBuilder.Entity<Staff>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Staffs)
                .HasForeignKey(s => s.DepartmentId);
        }

    }
}
