namespace Blueberry.Prism.Data.Entities.MtReporting;

public class MtFee
{
    public string Server { get; set; } = string.Empty;
    public int Login { get; set; }
    public decimal? NetPositions { get; set; } = 0;
    public decimal? Swaps { get; set; } = 0;
    public decimal? Commission { get; set; } = 0;
    public decimal? Dividend { get; set; } = 0;
}
