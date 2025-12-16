namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Dtos;

public class ActivitiesSummaryReportDto
{
    public decimal OpeningBalance { get; set; } = 0;
    public decimal Dividends { get; set; } = 0;
    public decimal Fees { get; set; } = 0;
    public decimal Financing { get; set; } = 0;
    public decimal TradePL { get; set; } = 0;
    public decimal Rollover { get; set; } = 0;
    public decimal PnL { get; set; } = 0;
    public decimal ClosingBalance { get; set; } = 0;
    public decimal MarginUsed { get; set; } = 0;
    public decimal OpenPnL { get; set; } = 0;
    public decimal Equity { get; set; } = 0;
    public decimal Deposit { get; set; } = 0;
    public decimal Withdrawal { get; set; } = 0;
}
