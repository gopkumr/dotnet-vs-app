using Microsoft.EntityFrameworkCore;
using Slice1.Onion.Domain;

namespace Slice1.Onion.Infrastructure;

public class Slice1DbContext : DbContext
{
    public Slice1DbContext(DbContextOptions<Slice1DbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        modelBuilder.Entity<Product>().Property(p => p.Name).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
    }
}
