using Microsoft.EntityFrameworkCore;
using WorkflowService.Models.Entities.Workflow;

namespace WorkflowService.Data
{
    /// <summary>
    /// The EF Core database context for WorkflowService.
    /// Connects exclusively to WorkflowDB — it has no knowledge of ECommerceDB.
    /// The two databases are completely independent; cross-service data
    /// is exchanged via HTTP, never via shared DbContext or shared tables.
    /// </summary>
    public class WorkflowDbContext : DbContext
    {
        public WorkflowDbContext(DbContextOptions<WorkflowDbContext> options)
            : base(options) { }

        #region DbSets

        public DbSet<ProductWorkflow>          ProductWorkflows          { get; set; }
        public DbSet<ProductPricingInventory>  ProductPricingInventories { get; set; }
        public DbSet<WorkflowAudit>            WorkflowAudits            { get; set; }

        #endregion

        #region Fluent API Configuration

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── ProductWorkflow ───────────────────────────────────────────────
            modelBuilder.Entity<ProductWorkflow>(entity =>
            {
                entity.ToTable("ProductWorkflows");
                entity.HasKey(e => e.Id);

                // Unique index ensures one workflow record per product.
                // ProductId is NOT a foreign key — there is no Product table in WorkflowDB.
                entity.HasIndex(e => e.ProductId)
                      .IsUnique()
                      .HasDatabaseName("IX_ProductWorkflows_ProductId");

                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(256);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });

            // ── ProductPricingInventory ───────────────────────────────────────
            modelBuilder.Entity<ProductPricingInventory>(entity =>
            {
                entity.ToTable("ProductPricingInventories");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.MRP).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.SalePrice).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(10);
                entity.Property(e => e.StockQuantity).IsRequired();
                entity.Property(e => e.StockStatus).IsRequired().HasMaxLength(20);

                // 1-to-1 with ProductWorkflow. Cascade delete removes pricing when workflow is deleted.
                entity.HasOne(e => e.ProductWorkflow)
                      .WithOne(w => w.PricingInventory)
                      .HasForeignKey<ProductPricingInventory>(e => e.ProductWorkflowId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── WorkflowAudit ─────────────────────────────────────────────────
            modelBuilder.Entity<WorkflowAudit>(entity =>
            {
                entity.ToTable("WorkflowAudits");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
                entity.Property(e => e.FromStatus).HasMaxLength(50);
                entity.Property(e => e.ToStatus).HasMaxLength(50);
                entity.Property(e => e.Remark).HasMaxLength(500);
                entity.Property(e => e.PerformedBy).IsRequired().HasMaxLength(256);
                entity.Property(e => e.PerformedAt).IsRequired();

                // Many audit rows per workflow record. Cascade delete removes audit history too.
                entity.HasOne(e => e.ProductWorkflow)
                      .WithMany(w => w.AuditHistory)
                      .HasForeignKey(e => e.ProductWorkflowId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        #endregion
    }
}
