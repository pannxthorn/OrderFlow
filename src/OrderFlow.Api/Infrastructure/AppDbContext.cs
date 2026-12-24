using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Domain;

namespace OrderFlow.Api.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().Property(o => o.CustomerName).HasMaxLength(200);
        modelBuilder.Entity<Order>().Property(o => o.Note).HasMaxLength(500);
        modelBuilder.Entity<OrderItem>().Property(i => i.ProductName).HasMaxLength(200);
        modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
    }
}