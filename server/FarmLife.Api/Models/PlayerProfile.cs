namespace FarmLife.Api.Models;

public class PlayerProfile
{
    public Guid Id { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public int Level { get; set; }

    public int Exp { get; set; }

    public int Coins { get; set; }

    public int Energy { get; set; }
}