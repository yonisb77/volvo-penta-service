using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceRad.Api.ServiceAdvice;

namespace ServiceRad.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>För <see cref="PostgresDbContext"/>, som har egna migreringar.</summary>
    protected AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<Engine> Engines => Set<Engine>();
    public DbSet<Advice> Advice => Set<Advice>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<AdviceEvent> AdviceEvents => Set<AdviceEvent>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<Rejection> Rejections => Set<Rejection>();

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

        builder.Entity<Advice>(e =>
        {
            e.Property(a => a.EngineSerialNumber).HasMaxLength(50);
            e.Property(a => a.Type).HasConversion<string>().HasMaxLength(30);
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(a => a.Urgency).HasConversion<string>().HasMaxLength(10);
            e.Property(a => a.Title).HasMaxLength(AdviceRules.TitleMaxLength);
            e.Property(a => a.Description).HasMaxLength(AdviceRules.TextMaxLength);
            e.Property(a => a.RecommendedCheck).HasMaxLength(AdviceRules.TextMaxLength);
            e.HasIndex(a => a.Status);
            e.HasOne(a => a.Engine).WithMany().HasForeignKey(a => a.EngineSerialNumber).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Dealer).WithMany().HasForeignKey(a => a.DealerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Analyst).WithMany().HasForeignKey(a => a.AnalystId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Assignment>(e =>
        {
            e.HasOne(x => x.Advice).WithMany(a => a.Assignments).HasForeignKey(x => x.AdviceId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Technician).WithMany().HasForeignKey(x => x.TechnicianId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.AssignedBy).WithMany().HasForeignKey(x => x.AssignedById).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.TechnicianId, x.Active });
        });

        builder.Entity<Report>(e =>
        {
            // Unikt index: databasen stoppar en andra rapport även om två anrop kommer samtidigt (MB-4).
            e.HasIndex(r => r.AdviceId).IsUnique();
            e.Property(r => r.Outcome).HasConversion<string>().HasMaxLength(20);
            e.Property(r => r.Action).HasMaxLength(AdviceRules.TextMaxLength);
            e.Property(r => r.Hours).HasPrecision(5, 2);
            e.HasOne(r => r.Advice).WithOne(a => a.Report).HasForeignKey<Report>(r => r.AdviceId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Technician).WithMany().HasForeignKey(r => r.TechnicianId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Assessment>(e =>
        {
            e.HasIndex(x => x.AdviceId).IsUnique();
            e.Property(x => x.Verdict).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.Comment).HasMaxLength(AdviceRules.TextMaxLength);
            e.HasOne(x => x.Advice).WithOne(a => a.Assessment).HasForeignKey<Assessment>(x => x.AdviceId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Analyst).WithMany().HasForeignKey(x => x.AnalystId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Rejection>(e =>
        {
            e.Property(x => x.Reason).HasMaxLength(AdviceRules.TextMaxLength);
            e.HasOne(x => x.Advice).WithMany(a => a.Rejections).HasForeignKey(x => x.AdviceId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Dealer).WithMany().HasForeignKey(x => x.DealerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.RejectedBy).WithMany().HasForeignKey(x => x.RejectedById).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AdviceEvent>(e =>
        {
            e.Property(x => x.FromStatus).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.ToStatus).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Text).HasMaxLength(300);
            e.HasOne(x => x.Advice).WithMany(a => a.Events).HasForeignKey(x => x.AdviceId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
