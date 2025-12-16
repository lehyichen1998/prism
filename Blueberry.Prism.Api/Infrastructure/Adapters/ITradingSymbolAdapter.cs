using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Adapters;

public interface ITradingSymbolAdapter
{
    public Task<IEnumerable<TradingSymbolDto>> GetTradingSymbols(string serverName);
    public Task<IEnumerable<TradingSymbolSecurityDto>> GetSecurities(string serverName);
    public Task UpdateSwap(string serverName, UpdateSwapForm updateSwapForm);
    public Task CreateHoliday(string serverName, CreateHolidayForm createHolidayForm);
    public Task UpdateSessions(string serverName, UpdateSessionForm updateSessionForm);
}
