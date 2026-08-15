namespace FarmLife.Api.Dtos;

public class FarmPlotDto
{
    public Guid Id { get; set; }

    public int PlotIndex { get; set; }

    public string State { get; set; } = string.Empty;

    public string? CropItemCode { get; set; }

    public DateTime? PlantedAt { get; set; }

    public DateTime? ReadyAt { get; set; }
}
