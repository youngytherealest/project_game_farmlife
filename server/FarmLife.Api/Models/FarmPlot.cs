namespace FarmLife.Api.Models;

public class FarmPlot
{
    public Guid Id { get; set; }

    public Guid PlayerProfileId { get; set; }

    public int PlotIndex { get; set; }

    public string State { get; set; } = string.Empty;

    public string? CropItemCode { get; set; }

    public DateTime? PlantedAt { get; set; }

    public DateTime? ReadyAt { get; set; }
}
