using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Application.Services;

public interface ITradingServerExternalService
{
    public Task<TradingServerPerformanceInfoDto?> GetPerformanceInfo(
        TradingServerDto tradingServer
    );
}
