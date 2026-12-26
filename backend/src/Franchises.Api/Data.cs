using Microsoft.EntityFrameworkCore;
namespace Franchises.Api;

public class Franchise { public int Id { get; set; } public required string Name { get; set; } }
public class Branch { public int Id { get; set; } public int FranchiseId { get; set; } public required string Name { get; set; } }
public class Product { public int Id { get; set; } public int BranchId { get; set; } public required string Name { get; set; } public int Stock { get; set; } }

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Franchise> Franchises => Set<Franchise>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Franchise>().Property(x => x.Name).HasMaxLength(Rules.MaxName);
        b.Entity<Branch>().Property(x => x.Name).HasMaxLength(Rules.MaxName);
        b.Entity<Product>().Property(x => x.Name).HasMaxLength(Rules.MaxName);
        b.Entity<Branch>().HasOne<Franchise>().WithMany().HasForeignKey(x => x.FranchiseId);
        b.Entity<Product>().HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId);
    }
}
