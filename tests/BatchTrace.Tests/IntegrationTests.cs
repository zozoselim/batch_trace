using Xunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.Patterns.Strategy;
using BatchTrace.API.Patterns.Observer;
using BatchTrace.API.Services;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.Tests;

public class IntegrationTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly BatchTraceDbContext _context;

    public IntegrationTests()
    {
        // Creates a separate temporary database for each test.
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<BatchTraceDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new BatchTraceDbContext(options);
        _context.Database.EnsureCreated();
    }

    // Creates the supplier and raw material needed for production tests.
    private async Task<RawMaterialBatch> CreateRawMaterialAsync()
    {
        var supplier = new Supplier
        {
            Name = "Test Supplier",
            Phone = "05551234567"
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        var rawMaterial = new RawMaterialBatch
        {
            BatchNumber = "RM-TEST-001",
            MaterialName = "Flour",
            Quantity = 100m,
            ReceivedDate = DateTime.Today.AddDays(-1),
            SupplierId = supplier.Id
        };

        _context.RawMaterialBatches.Add(rawMaterial);
        await _context.SaveChangesAsync();

        return rawMaterial;
    }
    // Creates a finished product waiting for quality inspection.
private async Task<FinishedProductBatch> CreateFinishedProductAsync()
{
    var productionOrder = new ProductionOrder
    {
        OrderNumber = "PO-TEST-003",
        ProductionDate = DateTime.Today,
        Status = ProductionStatuses.Completed
    };

    _context.ProductionOrders.Add(productionOrder);
    await _context.SaveChangesAsync();

    var finishedProduct = new FinishedProductBatch
    {
        BatchNumber = "FP-TEST-001",
        ProductionOrderId = productionOrder.Id,
        ProductionDate = DateTime.Today,
        Quantity = 100,
        Status = FinishedProductStatuses.Pending
    };

    _context.FinishedProductBatches.Add(finishedProduct);
    await _context.SaveChangesAsync();

    return finishedProduct;
}
// Creates related records for forward and backward traceability tests.
private async Task CreateTraceabilityDataAsync()
{
    var rawMaterial = await CreateRawMaterialAsync();
    var finishedProduct = await CreateFinishedProductAsync();

    // Connects the raw material to the production order.
    var materialUsage = new MaterialUsage
    {
        RawMaterialBatchId = rawMaterial.Id,
        ProductionOrderId = finishedProduct.ProductionOrderId,
        QuantityUsed = 30m
    };

    rawMaterial.Quantity -= 30m;

    var inspector = new User
    {
        Name = "Test Inspector",
        Email = "quality@test.com",
        Role = UserRoles.QualityControlStaff
    };

    var customer = new Customer
    {
        Name = "Test Market",
        Phone = "05551234567",
        Address = "Test Address"
    };

    _context.Users.Add(inspector);
    _context.Customers.Add(customer);
    _context.MaterialUsages.Add(materialUsage);

    await _context.SaveChangesAsync();

    // Approves the finished product before creating a shipment.
    var qualityService = new QualityInspectionService(
        _context, new NotificationObserver(_context));

    await qualityService.CreateAsync(
        new QualityInspectionRequestDto
        {
            FinishedProductBatchId = finishedProduct.Id,
            InspectionDate = DateTime.Today,
            Result = InspectionResults.Passed,
            Notes = "Product passed the quality inspection."
        },
        inspector.Id);

    // Creates a shipment linked to the finished product and customer.
    var shipmentService = new ShipmentService(_context);

    await shipmentService.CreateAsync(new ShipmentRequestDto
    {
        FinishedProductBatchId = finishedProduct.Id,
        CustomerId = customer.Id,
        ShipmentDate = DateTime.Today,
        Quantity = 20
    });

    _context.ChangeTracker.Clear();
}

    // IT-01: Checks that production creation also reduces material stock.
    [Fact]
    public async Task CreateProduction_ValidStock_UpdatesStock()
    {
        // Arrange
        var rawMaterial = await CreateRawMaterialAsync();
        var productionService = new ProductionService(_context);

        var request = new ProductionOrderRequestDto
        {
            OrderNumber = "PO-TEST-001",
            ProductionDate = DateTime.Today,
            Materials = new List<MaterialUsageRequestDto>
            {
                new MaterialUsageRequestDto
                {
                    RawMaterialBatchId = rawMaterial.Id,
                    QuantityUsed = 30m
                }
            }
        };

        // Act
        var result = await productionService.CreateAsync(request);

        // Clear tracked entities to read the saved database values.
        _context.ChangeTracker.Clear();

        var savedMaterial = await _context.RawMaterialBatches
            .FindAsync(rawMaterial.Id);

        var savedOrder = await _context.ProductionOrders
            .FindAsync(result.Id);

        var savedUsage = await _context.MaterialUsages
            .SingleAsync();

        // Assert
        Assert.NotNull(savedMaterial);
        Assert.NotNull(savedOrder);
        Assert.Equal(70m, savedMaterial!.Quantity);
        Assert.Equal(ProductionStatuses.Pending, savedOrder!.Status);
        Assert.Equal(30m, savedUsage.QuantityUsed);
        Assert.Equal(result.Id, savedUsage.ProductionOrderId);
        Assert.Equal(rawMaterial.Id, savedUsage.RawMaterialBatchId);
    }

    // IT-02: Checks that insufficient stock prevents production creation.
    [Fact]
    public async Task CreateProduction_InsufficientStock_RejectsOrder()
    {
        // Arrange
        var rawMaterial = await CreateRawMaterialAsync();
        var productionService = new ProductionService(_context);

        var request = new ProductionOrderRequestDto
        {
            OrderNumber = "PO-TEST-002",
            ProductionDate = DateTime.Today,
            Materials = new List<MaterialUsageRequestDto>
            {
                new MaterialUsageRequestDto
                {
                    RawMaterialBatchId = rawMaterial.Id,
                    QuantityUsed = 150m
                }
            }
        };

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => productionService.CreateAsync(request));

        _context.ChangeTracker.Clear();

        var savedMaterial = await _context.RawMaterialBatches
            .FindAsync(rawMaterial.Id);

        // Assert
        Assert.Contains("Insufficient stock", exception.Message);
        Assert.NotNull(savedMaterial);
        Assert.Equal(100m, savedMaterial!.Quantity);
        Assert.Empty(await _context.ProductionOrders.ToListAsync());
        Assert.Empty(await _context.MaterialUsages.ToListAsync());
    }
// IT-03: Checks that a failed inspection rejects the batch
// and creates notifications for the correct users.
[Fact]
public async Task FailedInspection_RejectsBatchAndCreatesNotifications()
{
    // Arrange
    var finishedProduct = await CreateFinishedProductAsync();

    var admin = new User
    {
        Name = "Test Admin",
        Email = "admin@test.com",
        Role = UserRoles.Administrator
    };

    var productionStaff = new User
    {
        Name = "Test Production Staff",
        Email = "production@test.com",
        Role = UserRoles.ProductionStaff
    };

    var inspector = new User
    {
        Name = "Test Inspector",
        Email = "quality@test.com",
        Role = UserRoles.QualityControlStaff
    };

    _context.Users.AddRange(admin, productionStaff, inspector);
    await _context.SaveChangesAsync();

    var observer = new NotificationObserver(_context);
    var qualityService = new QualityInspectionService(_context, observer);

    var request = new QualityInspectionRequestDto
    {
        FinishedProductBatchId = finishedProduct.Id,
        InspectionDate = DateTime.Today,
        Result = InspectionResults.Failed,
        Notes = "Product failed the quality inspection."
    };

    // Act
    var result = await qualityService.CreateAsync(request, inspector.Id);

    _context.ChangeTracker.Clear();

    var savedProduct = await _context.FinishedProductBatches
        .FindAsync(finishedProduct.Id);

    var savedInspection = await _context.QualityInspections
        .FindAsync(result.Id);

    var notifications = await _context.Notifications.ToListAsync();

    // Assert
    Assert.NotNull(savedProduct);
    Assert.Equal(FinishedProductStatuses.Rejected, savedProduct!.Status);

    Assert.NotNull(savedInspection);
    Assert.Equal(InspectionResults.Failed, savedInspection!.Result);

    // Only administrators and production staff should receive notifications.
    Assert.Equal(2, notifications.Count);
    Assert.Contains(notifications, n => n.UserId == admin.Id);
    Assert.Contains(notifications, n => n.UserId == productionStaff.Id);
    Assert.DoesNotContain(notifications, n => n.UserId == inspector.Id);

    // Each notification must refer to the failed inspection.
    Assert.All(notifications, notification =>
    {
        Assert.False(notification.IsRead);
        Assert.Equal(result.Id, notification.QualityInspectionId);
        Assert.Contains(finishedProduct.BatchNumber, notification.Message);
    });
}

// IT-04: Checks that a batch without quality approval cannot be shipped.
[Fact]
public async Task CreateShipment_UnapprovedBatch_RejectsShipment()
{
    // Arrange
    var finishedProduct = await CreateFinishedProductAsync();

    var customer = new Customer
    {
        Name = "Test Market",
        Phone = "05551234567",
        Address = "Test Address"
    };

    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();

    var shipmentService = new ShipmentService(_context);

    var request = new ShipmentRequestDto
    {
        FinishedProductBatchId = finishedProduct.Id,
        CustomerId = customer.Id,
        ShipmentDate = DateTime.Today,
        Quantity = 20
    };

    // Act
    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
        () => shipmentService.CreateAsync(request));

    _context.ChangeTracker.Clear();

    var savedProduct = await _context.FinishedProductBatches
        .FindAsync(finishedProduct.Id);

    // Assert
    Assert.Contains("Only approved batches can be shipped", exception.Message);

    // A rejected shipment must not change the database records.
    Assert.Empty(await _context.Shipments.ToListAsync());
    Assert.NotNull(savedProduct);
    Assert.Equal(100, savedProduct!.Quantity);
    Assert.Equal(FinishedProductStatuses.Pending, savedProduct.Status);
}
// IT-05: Checks forward tracing from raw material to shipment.
[Fact]
public async Task ForwardTrace_ReturnsRelatedProductionAndShipments()
{
    // Arrange
    await CreateTraceabilityDataAsync();

    var traceabilityService = new TraceabilityService(
        new ITraceabilityStrategy[]
        {
            new ForwardTraceStrategy(_context),
            new BackwardTraceStrategy(_context)
        });

    // Act
    var result = await traceabilityService.TraceAsync(
        "Forward", "RM-TEST-001");

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Forward", result!.TraceType);
    Assert.Equal("RM-TEST-001", result.BatchNumber);

    Assert.NotNull(result.SourceRawMaterial);
    Assert.Equal("Test Supplier",
        result.SourceRawMaterial!.SupplierName);

    var material = Assert.Single(result.RawMaterials);
    Assert.Equal("RM-TEST-001", material.BatchNumber);
    Assert.Equal(30m, material.QuantityUsed);

    var production = Assert.Single(result.ProductionOrders);
    Assert.Equal("PO-TEST-003", production.OrderNumber);

    var finishedProduct = Assert.Single(result.FinishedProducts);
    Assert.Equal("FP-TEST-001", finishedProduct.BatchNumber);
    Assert.Equal(FinishedProductStatuses.Approved,
        finishedProduct.Status);

    // Verifies that the correct shipment and customer are found.
    var shipment = Assert.Single(result.Shipments);
    Assert.Equal("Test Market", shipment.CustomerName);
    Assert.Equal("FP-TEST-001", shipment.BatchNumber);
    Assert.Equal(20, shipment.Quantity);
}

// IT-06: Checks backward tracing from finished product to supplier.
[Fact]
public async Task BackwardTrace_ReturnsRelatedRawMaterialsAndSupplier()
{
    // Arrange
    await CreateTraceabilityDataAsync();

    var traceabilityService = new TraceabilityService(
        new ITraceabilityStrategy[]
        {
            new ForwardTraceStrategy(_context),
            new BackwardTraceStrategy(_context)
        });

    // Act
    var result = await traceabilityService.TraceAsync(
        "Backward", "FP-TEST-001");

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Backward", result!.TraceType);
    Assert.Equal("FP-TEST-001", result.BatchNumber);

    var finishedProduct = Assert.Single(result.FinishedProducts);
    Assert.Equal("FP-TEST-001", finishedProduct.BatchNumber);

    var production = Assert.Single(result.ProductionOrders);
    Assert.Equal("PO-TEST-003", production.OrderNumber);

    // Verifies the original raw material and its supplier.
    var material = Assert.Single(result.RawMaterials);
    Assert.Equal("RM-TEST-001", material.BatchNumber);
    Assert.Equal("Flour", material.MaterialName);
    Assert.Equal("Test Supplier", material.SupplierName);
    Assert.Equal(30m, material.QuantityUsed);
    Assert.Equal(production.Id, material.ProductionOrderId);

    // Backward tracing does not include shipment information.
    Assert.Null(result.SourceRawMaterial);
    Assert.Empty(result.Shipments);
}
    // Releases the temporary database after each test.
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}