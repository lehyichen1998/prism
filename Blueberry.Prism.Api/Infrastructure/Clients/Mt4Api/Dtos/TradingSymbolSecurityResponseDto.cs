namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;

public class TradingSymbolSecurityResponseDto
{
    public IEnumerable<Security> Data { get; set; } = [];
}

public record Security(string Name, string Description);
