
namespace BatchTrace.API.Constants;

// Defines the raw materials used in bread production.
public static class MaterialTypes
{
    public const string Flour = "Flour";
    public const string Water = "Water";
    public const string Yeast = "Yeast";
    public const string Salt = "Salt";

    // Checks if the material type is valid.
    public static bool IsValid(string material)
    {
        return material == Flour ||
               material == Water ||
               material == Yeast ||
               material == Salt;
    }
}
