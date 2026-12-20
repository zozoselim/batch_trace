
namespace BatchTrace.API.DTOs;

// Provides a common response for both traceability strategies.
public class TraceabilityResponseDto
{
    // Indicates whether forward or backward tracing was performed.
    public string TraceType { get; set; } = string.Empty;

    // Stores the batch number entered by the user.
    public string BatchNumber { get; set; } = string.Empty;

    // Stores the starting raw material batch in forward tracing.
    public RawMaterialResponseDto? SourceRawMaterial { get; set; }

    // Contains raw materials related to the traced batch.
    public List<TraceMaterialDto> RawMaterials { get; set; } = new();

    // Contains production orders related to the traced batch.
    public List<ProductionOrderResponseDto> ProductionOrders
        { get; set; } = new();

    // Contains finished products related to the traced batch.
    public List<FinishedProductResponseDto> FinishedProducts
        { get; set; } = new();

    // Contains shipments and their customer information.
    public List<ShipmentResponseDto> Shipments
        { get; set; } = new();
}
