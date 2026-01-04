using BlazorSample.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorSample.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Part> Parts => Set<Part>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Part>()
            .HasIndex(part => part.Code)
            .IsUnique();
    }
}
