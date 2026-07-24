namespace FarmLife.Api.Models;

public class ItemDefinition
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string ItemType { get; set; } = string.Empty;

    public string Rarity { get; set; } = string.Empty;

    public int SellPrice { get; set; }

    public bool Stackable { get; set; }
}