namespace Blueberry.Prism.Api.Application.Dtos;

public class LiquidityMetricDto
{
    public decimal? Balance { get; set; }
    public decimal? NetExposure { get; set; }
    public decimal? NopLimit { get; set; }
    public decimal? NopUtilization { get; set; }
    public decimal? Margin { get; set; }
    public decimal? MarginUtilization { get; set; }
    public decimal? Pnl { get; set; }
    public decimal? FreeMoney { get; set; }
}
