namespace Blueberry.Prism.Data.Entities.MtReporting;

public class MtPnl
{
    public string Server { get; set; } = string.Empty;
    public int Login { get; set; }
    public decimal? TotalDailyPnl { get; set; } = 0;
    public decimal? RealizedPnl { get; set; } = 0;
    public decimal? FloatingChange { get; set; } = 0;
    public decimal? EquityChange { get; set; } = 0;
}
