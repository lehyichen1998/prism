using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt4;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;

namespace Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Services;

public class MtReportingChargesService : IMtReportingChargesService
{
    private readonly IMt4PnlRepository _mt4PnlRepository;
    private readonly IMt5PnlRepository _mt5PnlRepository;
    private readonly ILogger<MtReportingChargesService> _logger;
    private static readonly List<(string, string)> Databases =
        new()
        {
            ("MT4", "mt4live-bb"),
            ("MT4", "mt4live2-bb"),
            ("MT5", "mt5live-bb"),
            ("MT5", "mt5live2-bb"),
        };

    public MtReportingChargesService(
        IMt4PnlRepository mt4PnlRepository,
        IMt5PnlRepository mt5PnlRepository,
        ILogger<MtReportingChargesService> logger
    )
    {
        _mt4PnlRepository = mt4PnlRepository;
        _mt5PnlRepository = mt5PnlRepository;
        _logger = logger;
    }

    public async Task<List<MtPnl>> GetPnl(DateTime fromTime)
    {
        var tasks = Databases.Select(
            async (databaseInfo) =>
            {
                var (platform, database) = databaseInfo;

                try
                {
                    if (platform == "MT4")
                    {
                        var pnl = await _mt4PnlRepository.GetPnl(database, fromTime);
                        return pnl;
                    }
                    else
                    {
                        var pnl = await _mt5PnlRepository.GetPnl(database, fromTime);
                        return pnl;
                    }
                }
                catch (Exception e)
                {
                    _logger.LogWarning(
                        e,
                        "Error getting pnls for {database}: {message}",
                        database,
                        e.Message
                    );
                    return Enumerable.Empty<MtPnl>();
                }
            }
        );

        var results = await Task.WhenAll(tasks);

        return results.SelectMany(x => x).ToList();
    }

    public async Task<List<MtFee>> GetFees()
    {
        var tasks = Databases.Select(
            async (databaseInfo) =>
            {
                var (platform, database) = databaseInfo;

                try
                {
                    if (platform == "MT4")
                    {
                        var fees = await _mt4PnlRepository.GetFees(database);
                        return fees;
                    }
                    else
                    {
                        var fees = await _mt5PnlRepository.GetFees(database);
                        return fees;
                    }
                }
                catch (Exception e)
                {
                    _logger.LogWarning(
                        e,
                        "Error getting fees for {database}: {message}",
                        database,
                        e.Message
                    );
                    return Enumerable.Empty<MtFee>();
                }
            }
        );

        var results = await Task.WhenAll(tasks);

        return results.SelectMany(x => x).ToList();
    }
}
