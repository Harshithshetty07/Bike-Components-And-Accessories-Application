using ComponentService.Models;
using Microsoft.EntityFrameworkCore;

namespace ComponentService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Component> Components => Set<Component>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Component>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Category).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Brand).HasMaxLength(50);
            entity.Property(c => c.Description).HasMaxLength(500);
            entity.Property(c => c.Price).HasPrecision(10, 2);
        });
    }
}
