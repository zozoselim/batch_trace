
namespace BatchTrace.API.Constants;

// Defines the user roles used in the system.
public static class UserRoles
{
    public const string Administrator = "Administrator";

    public const string ProductionStaff = "Production Staff";

    public const string QualityControlStaff = "Quality Control Staff";

    public const string ShipmentStaff = "Shipment Staff";
    // Checks if the role is valid.
    public static bool IsValid(string role)
{
    return role == Administrator ||
           role == ProductionStaff ||
           role == QualityControlStaff ||
           role == ShipmentStaff;
}
}
