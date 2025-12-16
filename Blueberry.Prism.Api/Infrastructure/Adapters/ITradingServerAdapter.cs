using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Adapters;

public interface ITradingServerAdapter
{
    public Task<TradingServerPerformanceInfoDto?> GetPerformanceInfo(string serverName);
}
