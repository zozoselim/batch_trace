
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Models;

namespace BatchTrace.API.Data;

// Manages the connection between the models and the database.
public class BatchTraceDbContext : DbContext
{
    // Receives the database configuration.
    public BatchTraceDbContext(
        DbContextOptions<BatchTraceDbContext> options)
        : base(options)
    {
    }

    // Database tables used in the system.
    public DbSet<User> Users { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<RawMaterialBatch> RawMaterialBatches { get; set; }
    public DbSet<ProductionOrder> ProductionOrders { get; set; }
    public DbSet<MaterialUsage> MaterialUsages { get; set; }
    public DbSet<FinishedProductBatch> FinishedProductBatches { get; set; }
    public DbSet<QualityInspection> QualityInspections { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<Complaint> Complaints { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<CorrectionHistory> CorrectionHistory { get; set; }

// Defines the database rules for the models.
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Prevents duplicate email addresses.
    modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

    // Prevents duplicate raw material batch numbers.
    modelBuilder.Entity<RawMaterialBatch>()
        .HasIndex(r => r.BatchNumber)
        .IsUnique();

    // Prevents duplicate production order numbers.
    modelBuilder.Entity<ProductionOrder>()
        .HasIndex(p => p.OrderNumber)
        .IsUnique();

    // Prevents duplicate finished product batch numbers.
    modelBuilder.Entity<FinishedProductBatch>()
        .HasIndex(f => f.BatchNumber)
        .IsUnique();
    
// Prevents related records from being deleted automatically.
foreach (var entityType in modelBuilder.Model.GetEntityTypes())
{
    foreach (var foreignKey in entityType.GetForeignKeys())
    {
        foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
    }
}

}
}
