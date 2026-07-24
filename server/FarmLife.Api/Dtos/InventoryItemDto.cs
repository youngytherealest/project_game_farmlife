namespace FarmLife.Api.Dtos;

public class InventoryItemDto
{
    public string ItemCode { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;

    public string ItemType { get; set; } = string.Empty;

    public string Rarity { get; set; } = string.Empty;

    public int SellPrice { get; set; }

    public int Quantity { get; set; }
}
