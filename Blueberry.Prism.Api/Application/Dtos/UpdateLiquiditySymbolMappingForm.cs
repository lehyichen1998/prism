namespace Blueberry.Prism.Api.Application.Dtos;

public class UpdateLiquiditySymbolMappingForm
{
    public string ProviderSymbol { get; set; } = string.Empty;
    public bool AlertsEnabled { get; set; }
}
