using Blueberry.Prism.Api.Application.Enums;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public class UpdateSwapForm
{
    public TradingPlatform TradingPlatform { get; set; }
    public string TradingSymbol { get; set; } = string.Empty;
    public double AskRate { get; set; }
    public double BidRate { get; set; }
    public TradingSymbolSwapType SwapType { get; set; }
    public DateTime Date { get; set; }
}
