using System.Runtime.CompilerServices;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class Mt5PnlRepository : IMt5PnlRepository
{
    private readonly ReportingServerResolver _serverResolver;
    private static readonly Dictionary<string, string> ServerNameMap =
        new() { ["mt5live-bb"] = "MT5-1", ["mt5live2-bb"] = "MT5-2" };

    public Mt5PnlRepository(ReportingServerResolver serverResolver)
    {
        _serverResolver = serverResolver;
    }

    public async Task<List<MtPnl>> GetPnl(string databaseName, DateTime fromTime)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);
        var serverName = ServerNameMap.TryGetValue(databaseName, out var name) ? name : "MT5-1";

        await using var dbContext = new Mt5ReportingDbContext(connectionString);
        var sql = FormattableStringFactory.Create(
            $@"            
            SELECT 
                H.`Server`,
                H.Login, 
                round((Total_Daily_PnL) *
                    (CASE 
                        WHEN RIGHT(`Group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(`Group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(`Group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(`Group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(`Group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(`Group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(`Group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(`Group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END), 2) AS TotalDailyPnl,
                round(PnL*
                    (CASE 
                        WHEN RIGHT(`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) ,2) as RealizedPnl,
                round(Floating_Change *
                    (CASE 
                        WHEN RIGHT(`Group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(`Group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(`Group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(`Group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(`Group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(`Group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(`Group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(`Group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END), 2) AS FloatingChange,
                round(Equity_Change *
                    (CASE 
                        WHEN RIGHT(`Group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(`Group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(`Group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(`Group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(`Group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(`Group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(`Group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(`Group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END),2) AS EquityChange
            FROM
                (SELECT 
                    P.Login,
                    P.`Name`,
                    P.Email, 
                    PnL+ifnull((Floating-Floating_Last),0) AS Total_Daily_PnL,
                    PnL ,
                    ifnull((Floating-Floating_Last),0) Floating_Change,
                    ifnull((Equity-Equity_Last),0) Equity_Change,
                    P.`Group`,
                    P.`Server`
                FROM 
                    (SELECT
                        '{serverName}' as server,
                        b.Login,
                        DailyProfit + DailyStorage + DailyCommFee + DailyCommInstant + DailyCommRound AS PnL,
                        ifnull(Profit+ProfitStorage,0) AS Floating,
                        ifnull(a.ProfitEquity-a.EquityPrevDay,0) AS Equity,
                        b.`Group`,
                        b.Email,
                        b.`Name`
                    FROM
                        mt5_daily AS a
                        JOIN mt5_users AS b ON a.login = b.login
                    WHERE
                        b.`Group` REGEXP 'real\\\\D\\\\*'
                        AND Datetime = UNIX_TIMESTAMP(DATE_FORMAT('{fromTime:yyyy-MM-dd}', '%Y-%m-%d 23:59:59'))) AS P
                LEFT JOIN
                    (SELECT 
                        Login,
                        ifnull(Profit + ProfitStorage, 0) as Floating_Last,
                        ifnull(A.ProfitEquity-A.EquityPrevDay, 0) AS Equity_Last
                    FROM 
                        mt5_daily AS A
                    WHERE 
                        Datetime = UNIX_TIMESTAMP(DATE_FORMAT('{fromTime:yyyy-MM-dd}' - INTERVAL 1 DAY, '%Y-%m-%d 23:59:59'))) AS Q
                ON P.login = Q.login) as H"
        );

        var pnls = await dbContext.Database.SqlQuery<MtPnl>(sql).ToListAsync();

        return pnls ?? new List<MtPnl>();
    }

    public async Task<List<MtFee>> GetFees(string databaseName)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);
        var serverName = ServerNameMap.TryGetValue(databaseName, out var name) ? name : "MT5-1";

        await using var dbContext = new Mt5ReportingDbContext(connectionString);
        var sql = FormattableStringFactory.Create(
            $@"            
            SELECT 
                '{serverName}' AS `Server`,
                A.login AS `Login`,
                FORMAT(SUM(DISTINCT A.Volume) / 10000, 2) AS 'NetPositions',
                SUM(A.`Storage`) * 
                    (CASE 
                        WHEN RIGHT(B.`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(B.`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(B.`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(B.`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(B.`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(B.`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(B.`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(B.`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) AS `Swaps`,
                SUM(B.CommissionDaily) * 
                    (CASE 
                        WHEN RIGHT(B.`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(B.`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(B.`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(B.`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(B.`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(B.`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(B.`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(B.`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) AS Commission,
                SUM(B.DailyDividend) * 
                    (CASE 
                        WHEN RIGHT(B.`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(B.`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(B.`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(B.`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(B.`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(B.`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(B.`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(B.`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) AS `Dividend`
            FROM 
                mt5_positions AS A
            Inner JOIN 
                mt5_daily AS B ON B.LOGIN = A.LOGIN
            WHERE 
                B.`GROUP` LIKE 'real\\\\D%%'
            GROUP BY 
                A.login"
        );

        var fees = await dbContext.Database.SqlQuery<MtFee>(sql).ToListAsync();

        return fees ?? new List<MtFee>();
    }
}
