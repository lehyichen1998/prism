using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Shared.Facade;

namespace Blueberry.Prism.Api.Application.Facades;

public class TradingPriceFacade : ITradingPriceFacade
{
    private readonly ITradingPriceService _tradingPriceService;
    private readonly ITradingServerSlackService _tradingServerSlackService;

    public TradingPriceFacade(
        ITradingPriceService tradingPriceService,
        ITradingServerSlackService tradingServerSlackService
    )
    {
        _tradingPriceService = tradingPriceService;
        _tradingServerSlackService = tradingServerSlackService;
    }
         
    public async Task CheckPricesStatus(string slackTeamChannel)
    {
        var list = await _tradingPriceService.CheckPriceStatus();
        if (list?.Any() == true)
        {
            await _tradingServerSlackService.SendMessage(list.OrderBy(t => t.Symbol).Select(t => t.Symbol), slackTeamChannel);
        }
    }
}
