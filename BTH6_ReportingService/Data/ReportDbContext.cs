
using BTH6_ReportingService.Models;
using Microsoft.EntityFrameworkCore;

namespace BTH6_ReportingService.Data;

public class ReportDbContext : DbContext
{
    public ReportDbContext(DbContextOptions<ReportDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrderReport> OrderReports => Set<OrderReport>();

    public DbSet<ProductReport> ProductReports => Set<ProductReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrderReport>()
            .Property(x => x.TotalRevenue)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductReport>()
            .Property(x => x.Revenue)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductReport>()
            .Property(x => x.Cost)
            .HasPrecision(18, 2);
    }
}
