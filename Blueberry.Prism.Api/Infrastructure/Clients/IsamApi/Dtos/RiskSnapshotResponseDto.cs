namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Dtos;

public class RiskSnapshotResponseDto
{
    public string GroupName { get; set; } = string.Empty;
    public decimal Nop { get; set; }
    public decimal NopLimit { get; set; }
    public decimal NopUtilisation { get; set; }
    public decimal Collateral { get; set; }
    public decimal UnrealisedPnl { get; set; }
    public decimal NetEquity { get; set; }
    public decimal Requirement { get; set; }
    public decimal MarginExcess { get; set; }
    public decimal PreDeliveredCollateral { get; set; }
    public decimal MarginUtilisation { get; set; }
}
