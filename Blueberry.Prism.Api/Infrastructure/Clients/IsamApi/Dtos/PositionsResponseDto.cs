namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Dtos;

public class PositionsResponseDto
{
    public string Instrument { get; set; } = string.Empty;
    public decimal BaseQuantity { get; set; }
    public decimal ContraQuantity { get; set; }
    public decimal MarketValueUsd { get; set; }
    public decimal ExposureUsd { get; set; }
    public decimal UnrealisedPnlUsd { get; set; }
}
