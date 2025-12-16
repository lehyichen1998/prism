namespace Blueberry.Prism.Data.Entities.MtReporting;

public class MtPosition
{
    public string Server { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public decimal? Buy { get; set; } = 0;
    public decimal? Sell { get; set; } = 0;
    public decimal? NetPosition { get; set; } = 0;
}
