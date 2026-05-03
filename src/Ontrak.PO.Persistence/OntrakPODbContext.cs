using Microsoft.EntityFrameworkCore;
using Ontrak.PO.Domain.Entities;

namespace Ontrak.PO.Persistence;

public class OntrakPODbContext : DbContext
{
    public OntrakPODbContext(DbContextOptions<OntrakPODbContext> options) : base(options) { }

    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderDetail> PurchaseOrderDetails => Set<PurchaseOrderDetail>();
    public DbSet<ProformaInvoice> ProformaInvoices => Set<ProformaInvoice>();
    public DbSet<InvoiceRecord> InvoiceRecords => Set<InvoiceRecord>();
    public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();
    public DbSet<PackingList> PackingLists => Set<PackingList>();
    public DbSet<DetailPackingList> DetailPackingLists => Set<DetailPackingList>();
    public DbSet<OtherCost> OtherCosts => Set<OtherCost>();
    public DbSet<FlightBatch> FlightBatches => Set<FlightBatch>();
    public DbSet<CustomsDeclaration> CustomsDeclarations => Set<CustomsDeclaration>();
    public DbSet<SerialProduct> SerialProducts => Set<SerialProduct>();
    public DbSet<AppRole> AppRoles => Set<AppRole>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<TaxRecord> TaxRecords => Set<TaxRecord>();
    public DbSet<TrackingRecord> TrackingRecords => Set<TrackingRecord>();
    public DbSet<Deposit> Deposits => Set<Deposit>();
    public DbSet<DepositPoItem> DepositPoItems => Set<DepositPoItem>();
    public DbSet<ProductTest> ProductTests => Set<ProductTest>();
    public DbSet<ModuleTest> ModuleTests => Set<ModuleTest>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global configuration for decimal precision (18, 2)
        foreach (var property in modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetColumnType("decimal(18,2)");
        }
    }

    public override int SaveChanges()
    {
        SetTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
