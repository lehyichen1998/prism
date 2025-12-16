using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Services;

public interface ITradingServerService
{
    Task<IEnumerable<TradingServerDto>> GetTradingServers(
        TradingPlatform? platform = null,
        bool? isActive = null
    );

    Task UpdateTradingServer(Guid id, string action);
    Task UpdateTradingServer(Guid id, UpdateTradingServerForm form);
}
