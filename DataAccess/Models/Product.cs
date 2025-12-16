using System.Text.Json.Serialization;

namespace NickInventoryAuditor.DataAccess.Models;

public class Product
{
    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }
    [JsonPropertyName("code")]
    public long Scode { get; set; }
    [JsonPropertyName("productCode")]
    public long ProductCode { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
    [JsonPropertyName("price")]
    public long Price { get; set; }
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    [JsonPropertyName("location")]
    public string? Location { get; set; }
    [JsonPropertyName("supplier")]
    public string? Supplier { get; set; }
}
