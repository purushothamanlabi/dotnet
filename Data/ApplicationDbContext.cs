using first_last_dot_net.Modules.Products.Models;
using Microsoft.EntityFrameworkCore;

namespace first_last_dot_net.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.HasKey(product => product.Id);

            entity.Property(product => product.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(product => product.Description)
                .HasMaxLength(500);

            entity.Property(product => product.Price)
                .HasPrecision(18, 2);

            entity.Property(product => product.CreatedAt)
                .IsRequired();

            entity.Property(product => product.UpdatedAt);
        });
    }
}
