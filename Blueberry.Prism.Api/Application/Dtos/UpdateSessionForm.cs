using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public record Session(int OpenHour, int OpenMin, int CloseHour, int CloseMin);

public record QuoteSession(int DayOfWeek, List<Session> Sessions);

public record TradeSession(int DayOfWeek, List<Session> Sessions);

public class UpdateSessionForm
{
    public TradingPlatform TradingPlatform { get; set; }
    public string TradingSymbol { get; set; } = string.Empty;
    public List<QuoteSession> QuoteSessions { get; set; } = [];
    public List<TradeSession> TradeSessions { get; set; } = [];
}
