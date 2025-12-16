namespace Blueberry.Prism.Data.Entities;

public class LiquiditySymbolMultiplier
{
    public Guid Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal Multiplier { get; set; }
}
