namespace MyCrudOp.Data
{
    using Microsoft.EntityFrameworkCore;
    using MyCrudOp.Models;

    public class AppDbContext : DbContext
    {
        // Constructor to pass options (connection string etc.)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet represents the Product table in DB
        public DbSet<Product> Products { get; set; }

        public DbSet<Mobile> Mobiles { get; set; }

        // Optional: Fluent API configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");
            });
        }
    }
}