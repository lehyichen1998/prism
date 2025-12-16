namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;

public record Session(int OpenHour, int OpenMin, int CloseHour, int CloseMin);

public record Quotes(int Day, Session[] Sessions);

public record Trades(int Day, Session[] Sessions);

public record UpdateSessionsRequest(
    string Symbol,
    Quotes[]? QuoteSessions,
    Trades[]? TradeSessions
);
