namespace Franchises.Api;

public record NameRequest(string? Name);
public record ProductRequest(string? Name, int? Stock);
public record StockRequest(int? Stock);
public record FranchiseDto(int Id, string Name);
public record BranchDto(int Id, int FranchiseId, string Name);
public record ProductDto(int Id, int BranchId, string Name, int Stock);

public static class Rules
{
    public const int MaxName = 120;

    public static Dictionary<string, string[]> Name(string? name)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(name)) errors["name"] = ["Name is required."];
        else if (name.Trim().Length > MaxName) errors["name"] = [$"Name cannot exceed {MaxName} characters."];
        return errors;
    }

    public static Dictionary<string, string[]> Stock(int? stock, Dictionary<string, string[]>? errors = null)
    {
        errors ??= new();
        if (stock is null or < 0) errors["stock"] = ["Stock is required and must be zero or greater."];
        return errors;
    }
}
