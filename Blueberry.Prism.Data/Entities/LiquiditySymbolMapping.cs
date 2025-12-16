using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Data.Entities;

public class LiquiditySymbolMapping
{
    public Guid Id { get; set; }
    public LiquidityProvider Provider { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string ProviderSymbol { get; set; } = string.Empty;
    public bool AlertsEnabled { get; set; } = true;
}
