namespace Blueberry.Prism.Api.Application.Dtos;

public class EodReportDto
{
    public decimal? Equity { get; set; }
    public decimal? Balance { get; set; }
    public decimal? EquityDayChange { get; set; }
    public decimal? BalanceDayChange { get; set; }
    public decimal? TradePL { get; set; }
    public decimal? Dividends { get; set; }
    public decimal? Rollover { get; set; }
    public decimal? Financing { get; set; }
    public decimal? Commission { get; set; }
    public decimal? AdhocFees1 { get; set; }
    public decimal? AdhocFees2 { get; set; }
    public decimal? NetPL { get; set; }
    public decimal? MarginUsed { get; set; }
    public decimal? Margin { get; set; }
}
