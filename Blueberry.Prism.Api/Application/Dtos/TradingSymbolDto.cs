using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public class TradingSymbolDto
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public TradingPlatform TradingPlatform { get; set; }
    public string? TradingServer { get; set; }
}
