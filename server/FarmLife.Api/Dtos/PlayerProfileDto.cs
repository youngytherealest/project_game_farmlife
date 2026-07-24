namespace FarmLife.Api.Dtos;

public class PlayerProfileDto
{
    public Guid Id { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public int Level { get; set; }

    public int Exp { get; set; }

    public int Coins { get; set; }

    public int Energy { get; set; }

    public List<InventoryItemDto> InventoryItems { get; set; } = [];
}
