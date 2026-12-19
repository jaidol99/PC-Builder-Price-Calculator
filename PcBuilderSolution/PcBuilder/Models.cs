using System.Text.Json.Serialization;

namespace PcBuilder;

public class PartItem
{
    public string Category { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;

    // Computed, shown in the grid but not saved to the file.
    [JsonIgnore]
    public decimal Subtotal => Price * Quantity;
}

public class BuildFile
{
    public string BuildName { get; set; } = "My PC Build";
    public List<PartItem> Items { get; set; } = new();
}
