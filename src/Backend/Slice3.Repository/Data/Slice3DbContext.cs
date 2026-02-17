using Microsoft.EntityFrameworkCore;
using Slice3.Repository.Domain;

namespace Slice3.Repository.Data;

public class Slice3DbContext : DbContext
{
    public Slice3DbContext(DbContextOptions<Slice3DbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasKey(c => c.Id);
        modelBuilder.Entity<Customer>().Property(c => c.FullName).IsRequired().HasMaxLength(150);
        modelBuilder.Entity<Customer>().Property(c => c.Email).IsRequired().HasMaxLength(150);
    }
}
