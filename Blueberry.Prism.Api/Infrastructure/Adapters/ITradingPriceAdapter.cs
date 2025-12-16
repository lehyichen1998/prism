using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Adapters;

public interface ITradingPriceAdapter
{
    public Task<IEnumerable<TradingPriceDto>> GetStalePrices(string serverName);
}
