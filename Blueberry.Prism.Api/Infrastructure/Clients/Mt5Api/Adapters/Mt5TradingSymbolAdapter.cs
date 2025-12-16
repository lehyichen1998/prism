using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Factories;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Helpers;
using Blueberry.Prism.Api.Infrastructure.Utils;
using Blueberry.Prism.Data.Enums;
using MetaQuotes.MT5CommonAPI;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;

public class Mt5TradingSymbolAdapter : ITradingSymbolAdapter
{
    private readonly IMt5ManagerFactory _mt5ManagerFactory;
    private string _ignorePath = @"*,!Old Symbols\*,!TEST\*";

    public Mt5TradingSymbolAdapter(IMt5ManagerFactory mt5ManagerFactory)
    {
        _mt5ManagerFactory = mt5ManagerFactory;
    }

    public async Task<IEnumerable<TradingSymbolDto>> GetTradingSymbols(string serverName)
    {
        using var mt5Manager = _mt5ManagerFactory.Initialise();
        var mt5Client = mt5Manager.ManagerClient;
        await mt5Manager.ManagerConnect(serverName);

        using var symbols = mt5Client.SymbolCreateArray();
        var result = mt5Client.SymbolRequestArray(_ignorePath, null, symbols);
        if (result != MTRetCode.MT_RET_OK)
            throw new ArgumentException(
                $"Could not get active symbols for server {serverName} because of error: {result}"
            );

        var activeSymbols = new List<TradingSymbolDto>();
        var symbolArray = symbols.ToArray();
        foreach (var mt5Symbol in symbolArray)
        {
            var tradeMode = mt5Symbol.TradeMode();
            if (tradeMode is CIMTConSymbol.EnTradeMode.TRADE_DISABLED)
                continue;
            activeSymbols.Add(
                new TradingSymbolDto
                {
                    Name = mt5Symbol.Symbol(),
                    Path = mt5Symbol.Path(),
                    TradingPlatform = TradingPlatform.MT5,
                    TradingServer = serverName,
                }
            );
        }
        return activeSymbols;
    }

    public Task<IEnumerable<TradingSymbolSecurityDto>> GetSecurities(string serverName)
    {
        return Task.FromResult<IEnumerable<TradingSymbolSecurityDto>>(
            [
                new TradingSymbolSecurityDto
                {
                    Name = "All",
                    TradingPlatform = TradingPlatform.MT5,
                    TradingServer = serverName,
                },
            ]
        );
    }

    public async Task UpdateSwap(string serverName, UpdateSwapForm updateSwapForm)
    {
        using var mt5Manager = _mt5ManagerFactory.Initialise();
        await mt5Manager.AdminConnect(serverName);
        var mt5Client = mt5Manager.AdminClient;
        var symbol = mt5Client.SymbolCreate();
        var getResult = mt5Client.SymbolGet(updateSwapForm.TradingSymbol, symbol);

        if (getResult != MTRetCode.MT_RET_OK)
            return;

        symbol.SwapLong(updateSwapForm.BidRate);
        symbol.SwapShort(updateSwapForm.AskRate);
        symbol.SwapMode((uint)updateSwapForm.SwapType.ToSwapMode());

        var updateResult = await Task.Run(() => mt5Client.SymbolUpdate(symbol));

        if (updateResult != MTRetCode.MT_RET_OK)
        {
            throw new ArgumentException(
                $"Could not update swaps for symbol {updateSwapForm.TradingSymbol} because of error: {updateResult}"
            );
        }
    }

    public async Task CreateHoliday(string serverName, CreateHolidayForm createHolidayForm)
    {
        using var mt5Manager = _mt5ManagerFactory.Initialise();
        await mt5Manager.AdminConnect(serverName);
        var mt5Client = mt5Manager.AdminClient;
        var symbol = mt5Client.SymbolCreate();
        var getResult = createHolidayForm.TradingSymbol is not null
            ? mt5Client.SymbolGet(createHolidayForm.TradingSymbol, symbol)
            : MTRetCode.MT_RET_OK;
        var total = mt5Client.HolidayTotal();
        var year = (uint)createHolidayForm.Date.Year;
        var month = (uint)createHolidayForm.Date.Month;
        var day = (uint)createHolidayForm.Date.Day;
        var from = (uint)TimeUtils.ConvertTimeToMinutes(createHolidayForm.StartTime);
        var to = (uint)TimeUtils.ConvertTimeToMinutes(createHolidayForm.EndTime);

        if (getResult != MTRetCode.MT_RET_OK)
            return;
        var security = createHolidayForm.Security == "All" ? "*" : createHolidayForm.Security;
        var path = string.Empty;

        if (createHolidayForm.TradingSymbol is not null)
        {
            path = symbol.Path();
        }

        if (security is not null)
        {
            path = security != "*" ? $"{security}\\*" : security;
        }

        for (uint i = 0; i < total; i++)
        {
            var currentHoliday = mt5Client.HolidayCreate();
            mt5Client.HolidayNext(i, currentHoliday);

            if (
                currentHoliday.Year() == year
                && currentHoliday.Month() == month
                && currentHoliday.Day() == day
                && currentHoliday.WorkFrom() == from
                && currentHoliday.WorkTo() == to
                && (
                    createHolidayForm.Description is null
                    || currentHoliday.Description() == createHolidayForm.Description
                )
            )
            {
                currentHoliday.SymbolAdd(path);
                if (createHolidayForm.Description is not null)
                {
                    currentHoliday.Description(createHolidayForm.Description);
                }

                var result = await Task.Run(() => mt5Client.HolidayUpdate(currentHoliday));

                if (result != MTRetCode.MT_RET_OK)
                {
                    throw new ArgumentException(
                        $"Could not create holiday for server {serverName} because of error: {result}"
                    );
                }

                return;
            }
        }

        var holiday = mt5Client.HolidayCreate();

        holiday.Mode(CIMTConHoliday.EnHolidayMode.HOLIDAY_ENABLED);
        holiday.Year(year);
        holiday.Month(month);
        holiday.Day(day);
        holiday.WorkFrom(from);
        holiday.WorkTo(to);
        holiday.SymbolAdd(path);
        if (createHolidayForm.Description is not null)
        {
            holiday.Description(createHolidayForm.Description);
        }

        var newResult = await Task.Run(() => mt5Client.HolidayUpdate(holiday));

        if (newResult != MTRetCode.MT_RET_OK)
        {
            throw new ArgumentException(
                $"Could not create holiday for server {serverName} because of error: {newResult}"
            );
        }
    }

    public async Task UpdateSessions(string serverName, UpdateSessionForm updateSessionForm)
    {
        using var mt5Manager = _mt5ManagerFactory.Initialise();
        await mt5Manager.AdminConnect(serverName);
        var mt5Client = mt5Manager.AdminClient;
        var symbol = mt5Client.SymbolCreate();
        var getResult = mt5Client.SymbolGet(updateSessionForm.TradingSymbol, symbol);

        if (getResult != MTRetCode.MT_RET_OK)
            return;

        foreach (var quoteSession in updateSessionForm.QuoteSessions)
        {
            var day = (uint)quoteSession.DayOfWeek;
            symbol.SessionQuoteClear(day);
            symbol.SessionTradeClear(day);
            var session = mt5Client.SymbolSessionCreate();
            for (var i = 0; i < quoteSession.Sessions.Count; i++)
            {
                session.Open(
                    (uint)
                        TimeUtils.ConvertTimeToMinutes(
                            quoteSession.Sessions[i].OpenHour,
                            quoteSession.Sessions[i].OpenMin
                        )
                );
                session.Close(
                    (uint)
                        TimeUtils.ConvertTimeToMinutes(
                            quoteSession.Sessions[i].CloseHour,
                            quoteSession.Sessions[i].CloseMin
                        )
                );
                var quoteUpdateResult = symbol.SessionQuoteAdd(day, session);
            }
        }

        foreach (var tradeSession in updateSessionForm.TradeSessions)
        {
            var day = (uint)tradeSession.DayOfWeek;
            symbol.SessionTradeClear(day);
            var session = mt5Client.SymbolSessionCreate();
            for (var i = 0; i < tradeSession.Sessions.Count; i++)
            {
                session.Open(
                    (uint)
                        TimeUtils.ConvertTimeToMinutes(
                            tradeSession.Sessions[i].OpenHour,
                            tradeSession.Sessions[i].OpenMin
                        )
                );
                session.Close(
                    (uint)
                        TimeUtils.ConvertTimeToMinutes(
                            tradeSession.Sessions[i].CloseHour,
                            tradeSession.Sessions[i].CloseMin
                        )
                );
                var quoteUpdateResult = symbol.SessionTradeAdd(day, session);
            }
        }

        var updateResult = await Task.Run(() => mt5Client.SymbolUpdate(symbol));

        if (updateResult != MTRetCode.MT_RET_OK)
        {
            throw new ArgumentException(
                $"Could not update sessions for symbol {updateSessionForm.TradingSymbol} because of error: {updateResult}"
            );
        }
    }
}
