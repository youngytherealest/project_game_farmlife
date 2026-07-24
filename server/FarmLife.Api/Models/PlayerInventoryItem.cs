namespace FarmLife.Api.Models;

public class PlayerInventoryItem
{
    public Guid Id { get; set; }

    public Guid PlayerProfileId { get; set; }

    public string ItemCode { get; set; } = string.Empty;

    public int Quantity { get; set; }
}