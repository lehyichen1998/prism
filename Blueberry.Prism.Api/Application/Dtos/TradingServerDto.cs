using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public class TradingServerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TradingPlatform Platform { get; set; }
    public bool IsActive { get; set; }
    public bool AlertsEnabled { get; set; }
    public int FreeMemoryThreshold { get; set; }
}
