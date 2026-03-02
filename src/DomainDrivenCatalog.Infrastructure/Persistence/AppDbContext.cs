using DomainDrivenCatalog.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace DomainDrivenCatalog.Infrastructure.Persistence;

/// <summary>
/// Application DbContext. Uses EF Core with interceptors and configurations.
/// </summary>
public sealed class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
