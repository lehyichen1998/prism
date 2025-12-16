using Blueberry.Prism.Api.Application.Enums;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Helpers;

public static class TradingSymbolSwapModeHelper
{
    public static TradingSymbolSwapMode ToSwapMode(this TradingSymbolSwapType type) =>
        type switch
        {
            TradingSymbolSwapType.Points => TradingSymbolSwapMode.Points,
            TradingSymbolSwapType.Money => TradingSymbolSwapMode.SymbolCurrency,
            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Invalid TradingSymbolSwapType"
            ),
        };
}
