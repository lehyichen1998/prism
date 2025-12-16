using CsvHelper.Configuration.Attributes;

namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Dtos;

public class AccountSummaryReportDto
{
    [Name("currency")]
    public string? Currency { get; set; }

    [Name("cashBalanceBF")]
    public decimal CashBalanceBF { get; set; } = 0;

    [Name("deposits")]
    public decimal Deposits { get; set; } = 0;

    [Name("withdrawals")]
    public decimal Withdrawals { get; set; } = 0;

    [Name("realisedPL")]
    public decimal RealisedPL { get; set; } = 0;

    [Name("swapsFinancing")]
    public decimal SwapsFinancing { get; set; } = 0;

    [Name("commissions")]
    public decimal Commissions { get; set; } = 0;

    [Name("corporateActions")]
    public decimal CorporateActions { get; set; } = 0;

    [Name("fees")]
    public decimal Fees { get; set; } = 0;

    [Name("ccyConversion")]
    public decimal CcyConversion { get; set; } = 0;

    [Name("cashBalanceCF")]
    public decimal CashBalanceCF { get; set; } = 0;

    [Name("creditLine")]
    public decimal CreditLine { get; set; } = 0;

    [Name("unrealisedPL")]
    public decimal UnrealisedPL { get; set; } = 0;

    [Name("accountEquity")]
    public decimal AccountEquity { get; set; } = 0;

    [Name("requiredMargin")]
    public decimal RequiredMargin { get; set; } = 0;

    [Name("freeEquity")]
    public decimal FreeEquity { get; set; } = 0;

    [Name("fxRate")]
    public decimal FxRate { get; set; } = 0;

    [Name("baseCcy")]
    public string? BaseCcy { get; set; }

    [Name("impactOfFx")]
    public decimal ImpactOfFx { get; set; } = 0;
}
