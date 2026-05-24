using Microsoft.EntityFrameworkCore;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get;set; }

    public DbSet<Business> Businesses { get; set; }

    public DbSet<Offer> Offers { get; set; }

    public DbSet<OfferSlot> OfferSlots { get; set; }

    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Booking -> User relationship
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Booking -> OfferSlot relationship
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.OfferSlot)
            .WithMany()
            .HasForeignKey(b => b.OfferSlotId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}