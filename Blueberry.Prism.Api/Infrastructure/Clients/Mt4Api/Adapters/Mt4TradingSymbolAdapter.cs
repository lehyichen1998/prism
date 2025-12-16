using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Helpers;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Services;
using Blueberry.Prism.Api.Infrastructure.Utils;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Adapters;

public class Mt4TradingSymbolAdapter : ITradingSymbolAdapter
{
    private readonly ILogger<Mt4TradingSymbolAdapter> _logger;

    private readonly IMt4ApiClient _mt4ApiClient;

    public Mt4TradingSymbolAdapter(
        ILogger<Mt4TradingSymbolAdapter> logger,
        IMt4ApiClient mt4ApiClient
    )
    {
        _logger = logger;
        _mt4ApiClient = mt4ApiClient;
    }

    public async Task<IEnumerable<TradingSymbolDto>> GetTradingSymbols(string serverName)
    {
        var result = await _mt4ApiClient.Get($"/server/{serverName}/symbols");

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get active symbols for server {Server} because of error: {Trace}",
                serverName,
                content
            );

            return Enumerable.Empty<TradingSymbolDto>();
        }

        var symbolResponse = await result.Content.ReadFromJsonAsync<TradingSymbolResponseDto>();

        return symbolResponse?.Data.Select(symbol => new TradingSymbolDto
            {
                Name = symbol.Name,
                TradingPlatform = TradingPlatform.MT4,
                TradingServer = serverName,
            }) ?? Enumerable.Empty<TradingSymbolDto>();
    }

    public async Task<IEnumerable<TradingSymbolSecurityDto>> GetSecurities(string serverName)
    {
        var result = await _mt4ApiClient.Get($"/server/{serverName}/symbol-groups");

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get securities for server {Server} because of error: {Trace}",
                serverName,
                content
            );

            return Enumerable.Empty<TradingSymbolSecurityDto>();
        }

        var symbolResponse =
            await result.Content.ReadFromJsonAsync<TradingSymbolSecurityResponseDto>();

        return (
            symbolResponse?.Data.Select(symbol => new TradingSymbolSecurityDto
            {
                Name = symbol.Name,
                TradingPlatform = TradingPlatform.MT4,
                TradingServer = serverName,
            }) ?? Enumerable.Empty<TradingSymbolSecurityDto>()
        ).Prepend(
            new TradingSymbolSecurityDto
            {
                Name = "All",
                TradingPlatform = TradingPlatform.MT4,
                TradingServer = serverName,
            }
        );
    }

    public async Task UpdateSwap(string serverName, UpdateSwapForm updateSwapForm)
    {
        var body = new UpdateSwapRequest(
            updateSwapForm.TradingSymbol,
            updateSwapForm.BidRate,
            updateSwapForm.AskRate,
            (int)updateSwapForm.SwapType.ToSwapMode()
        );
        var result = await _mt4ApiClient.Post($"/server/{serverName}/symbols/swap", body);

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            throw new ArgumentException(
                $"Could not get active symbols for server {serverName} because of error: {content}"
            );
        }
    }

    public async Task CreateHoliday(string serverName, CreateHolidayForm createHolidayForm)
    {
        var body = new CreateHolidayRequest(
            createHolidayForm.TradingSymbol ?? createHolidayForm.Security ?? "",
            createHolidayForm.Date,
            TimeUtils.ConvertTimeToMinutes(createHolidayForm.StartTime),
            TimeUtils.ConvertTimeToMinutes(createHolidayForm.EndTime),
            createHolidayForm.Description ?? null
        );

        var result = await _mt4ApiClient.Post($"/server/{serverName}/symbols/holiday", body);

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            throw new ArgumentException(
                $"Could not create holiday for server {serverName} because of error: {content}"
            );
        }
    }

    public async Task UpdateSessions(string serverName, UpdateSessionForm updateSessionForm)
    {
        var body = new UpdateSessionsRequest(
            updateSessionForm.TradingSymbol,
            updateSessionForm
                .QuoteSessions?.Select(quotes => new Quotes(
                    quotes.DayOfWeek,
                    quotes
                        .Sessions.Select(session => new Dtos.Session(
                            session.OpenHour,
                            session.OpenMin,
                            session.CloseHour,
                            session.CloseMin
                        ))
                        .ToArray()
                ))
                .ToArray(),
            updateSessionForm
                .TradeSessions?.Select(trades => new Trades(
                    trades.DayOfWeek,
                    trades
                        .Sessions.Select(session => new Dtos.Session(
                            session.OpenHour,
                            session.OpenMin,
                            session.CloseHour,
                            session.CloseMin
                        ))
                        .ToArray()
                ))
                .ToArray()
        );

        var result = await _mt4ApiClient.Post($"/server/{serverName}/symbols/sessions", body);

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            throw new ArgumentException(
                $"Could not update sessions for server {serverName} because of error: {content}"
            );
        }
    }
}
