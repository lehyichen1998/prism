using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public class CreateHolidayForm
{
    public TradingPlatform TradingPlatform { get; set; }
    public string? TradingSymbol { get; set; }
    public string? TradingServer { get; set; }
    public string? Security { get; set; }
    public string? Description { get; set; }
    public DateOnly Date { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}
