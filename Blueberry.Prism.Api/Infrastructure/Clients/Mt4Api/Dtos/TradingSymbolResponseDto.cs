namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;

public class TradingSymbolResponseDto
{
    public IEnumerable<Symbol> Data { get; set; } = [];
}

public record Symbol(
    string Name,
    string Type,
    double ContractSize,
    double Point,
    string MarginCurrency,
    string ProfitCurrency
);
