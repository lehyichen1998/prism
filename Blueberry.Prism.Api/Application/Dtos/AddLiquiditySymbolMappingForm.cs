using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public class AddLiquiditySymbolMappingForm : UpdateLiquiditySymbolMappingForm
{
    public LiquidityProvider Provider { get; set; }
    public string Symbol { get; set; } = string.Empty;
}
