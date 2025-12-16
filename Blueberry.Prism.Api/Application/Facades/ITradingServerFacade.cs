using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;

public interface ITradingServerFacade
{
    Task<IEnumerable<TradingServerDto>> GetTradingServers(
        TradingPlatform? platform = null,
        bool? isActive = null
    );
    Task UpdateTradingServer(Guid id, string action);
    Task UpdateTradingServer(Guid id, UpdateTradingServerForm form);
    Task CheckServerPerformance();
}
