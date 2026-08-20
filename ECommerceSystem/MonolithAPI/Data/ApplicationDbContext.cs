using Microsoft.EntityFrameworkCore;
using MonolithAPI.Models.Entities.Authentication;
using MonolithAPI.Models.Entities.Catalog;

namespace MonolithAPI.Data
{
    /// <summary>
    /// The EF Core database context for MonolithAPI.
    /// Connects to ECommerceDB and owns all authentication and catalog entities.
    /// WorkflowService has its own separate context (WorkflowDbContext) — these two never share a database.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        #region DbSets

        /// <summary>Authentication entities.</summary>
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        /// <summary>Catalog entities.</summary>
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        #endregion

        #region Fluent API Configuration

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Role ─────────────────────────────────────────────────────────
            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(r => r.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(r => r.Name).IsUnique();
            });

            // ── User ─────────────────────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.CreatedAt).IsRequired();

                entity.HasIndex(u => u.Email).IsUnique();

                entity.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Category ─────────────────────────────────────────────────────
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.CategoryId);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.IsActive).HasDefaultValue(true);
            });

            // ── Product ──────────────────────────────────────────────────────
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.ProductId);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.SKU).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Description).HasMaxLength(1000);
                entity.Property(p => p.Brand).HasMaxLength(100);
                entity.Property(p => p.IsActive).HasDefaultValue(true);

                // SKU must be unique across all products.
                entity.HasIndex(p => p.SKU).IsUnique();

                // Restrict delete — cannot delete a category that still has products.
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        #endregion
    }
}
