using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Application.Services;

public interface ITradingPriceService
{
    Task<IEnumerable<TradingPriceDto>> CheckPriceStatus();
}
