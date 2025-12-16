namespace Blueberry.Prism.Api.Application.Dtos;

public class LiquiditySymbolMultiplierDto
{
    public Guid Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal Multiplier { get; set; }
}
