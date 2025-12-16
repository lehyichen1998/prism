namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Dtos;

public class PositionsResponseDto
{
    public IEnumerable<PositionRecord> Data { get; set; } = [];
}

public record PositionRecord(
    string CoreSymbol,
    decimal Position,
    decimal Margin,
    decimal MarginRate,
    decimal FloatingPnLInAccountCurrency
);
