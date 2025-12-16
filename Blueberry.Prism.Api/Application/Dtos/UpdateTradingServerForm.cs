namespace Blueberry.Prism.Api.Application.Dtos;

public class UpdateTradingServerForm
{
    public int? FreeMemoryThreshold { get; set; }
    public bool? IsActive { get; set; }
    public bool? AlertsEnabled { get; set; }
}
