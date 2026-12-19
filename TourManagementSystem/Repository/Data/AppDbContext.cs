

using Domain.Models;
using Microsoft.EntityFrameworkCore;
namespace Repository.Data
{
    public class AppDbContext : DbContext
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Tour)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TourId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .Property(b => b.UnitPrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Tour>()
                .Property(t => t.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(254)
                .UseCollation("Latin1_General_100_CI_AS");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }

         public DbSet<Tour> Tours { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
         public DbSet<User> Users { get; set; } = null!;

       protected  override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;" +
                "Database=TourReservation;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate =True;");
        }


    }
}
