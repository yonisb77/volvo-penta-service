using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ServiceRad.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<int>, int>(options)
{
    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<Engine> Engines => Set<Engine>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Dealer>(e =>
        {
            e.Property(d => d.Name).HasMaxLength(200);
            e.Property(d => d.City).HasMaxLength(100);
            e.Property(d => d.Country).HasMaxLength(100);
        });

        builder.Entity<AppUser>(e =>
        {
            e.Property(u => u.Name).HasMaxLength(200);
            e.Property(u => u.Role).HasMaxLength(20);
            e.HasOne(u => u.Dealer)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DealerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Engine>(e =>
        {
            e.HasKey(m => m.SerialNumber);
            e.Property(m => m.SerialNumber).HasMaxLength(50);
            e.Property(m => m.Model).HasMaxLength(100);
            e.Property(m => m.Use).HasConversion<string>().HasMaxLength(20);
            e.Property(m => m.Location).HasMaxLength(200);
            e.Property(m => m.Customer).HasMaxLength(200);
            e.HasOne(m => m.Dealer)
                .WithMany(d => d.Engines)
                .HasForeignKey(m => m.DealerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
