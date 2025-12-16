namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Dtos;

public class MarginAccountResponseDto
{
    public decimal Balance { get; set; }
    public decimal AccountCredit { get; set; }
    public decimal UnrealizedPnL { get; set; }
    public decimal Equity { get; set; }
    public decimal Margin { get; set; }
    public decimal FreeMargin { get; set; }
    public decimal MarginUtilizationPercentage { get; set; }
    public bool AutoLiquidationEnabled { get; set; }
    public decimal MarginCallPercentage { get; set; }
}
