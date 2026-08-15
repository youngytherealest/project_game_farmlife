namespace FarmLife.Api.Dtos;

public class FarmStateDto
{
    public Guid PlayerProfileId { get; set; }

    public List<FarmPlotDto> Plots { get; set; } = [];
}
