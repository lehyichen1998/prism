using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Application.Services;

public interface ITradingSymbolService
{
    public Task<IEnumerable<TradingSymbolDto>> GetTradingSymbols();
    public Task<IEnumerable<TradingSymbolSecurityDto>> GetSecurities();
    public Task UpdateSwap(UpdateSwapForm updateSwapForm);
    public Task CreateHoliday(CreateHolidayForm createHolidayForm);
    public Task UpdateSessions(UpdateSessionForm updateSessionForm);
}
