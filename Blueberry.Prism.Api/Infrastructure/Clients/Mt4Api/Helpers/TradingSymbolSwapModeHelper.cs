using Blueberry.Prism.Api.Application.Enums;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Helpers;

public static class TradingSymbolSwapModeHelper
{
    public static TradingSymbolSwapMode ToSwapMode(this TradingSymbolSwapType type) =>
        type switch
        {
            TradingSymbolSwapType.Points => TradingSymbolSwapMode.Points,
            TradingSymbolSwapType.Money => TradingSymbolSwapMode.Money,
            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Invalid TradingSymbolSwapType"
            ),
        };
}
