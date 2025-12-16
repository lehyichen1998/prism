using System.Runtime.CompilerServices;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt4;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class Mt4PnlRepository : IMt4PnlRepository
{
    private readonly ReportingServerResolver _serverResolver;
    private static readonly Dictionary<string, string> ServerNameMap =
        new() { ["mt4live-bb"] = "MT4-1", ["mt4live2-bb"] = "MT4-2" };

    public Mt4PnlRepository(ReportingServerResolver serverResolver)
    {
        _serverResolver = serverResolver;
    }

    public async Task<List<MtPnl>> GetPnl(string databaseName, DateTime fromTime)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);
        var serverName = ServerNameMap.TryGetValue(databaseName, out var name) ? name : "MT4-1";

        await using var dbContext = new Mt4ReportingDbContext(connectionString);
        var sql = FormattableStringFactory.Create(
            $@"            
            SELECT 
                H.`Server`,
                H.Login, 
                round((Total_Daily_PnL)*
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
                    END), 2) TotalDailyPnl,
                round(PnL *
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
                    END), 2) as RealizedPnl,
                round(Floating_Change *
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
                    END), 2) FloatingChange,
                round(Equity_Change *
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
                    END), 2) EquityChange
            FROM
                (SELECT
                    P.Login,
                    P.`Name`,
                    P.Email,
                    PnL + ifnull((Floating-Floating_Last), 0) AS Total_Daily_PnL,
                    PnL ,
                    ifnull((Floating-Floating_Last), 0) Floating_Change,
                    ifnull((Equity-Equity_Last), 0) Equity_Change,
                    P.`Group`,
                    P.`Server`
                FROM
                    (SELECT
                        '{serverName}' AS Server,
                        b.Login,
                        PROFIT_CLOSED AS PnL,
                        ifnull(Profit, 0) as Floating,
                        ifnull(a.EQUITY, 0) AS Equity,
                        b.`Group`,
                        b.Email,
                        b.`Name`
                    FROM
                        MT4_DAILY AS a,
                        MT4_USERS as b
                    WHERE
                        b.`Group` REGEXP '^D_*'
                        AND a.Login = b.Login
                        AND time = DATE_FORMAT('{fromTime:yyyy-MM-dd}', '%Y-%m-%d 23:59:59')) AS P
                    LEFT JOIN
                    (SELECT
                        Login,
                        ifnull(profit, 0) as Floating_Last,
                        ifnull(A.EQUITY, 0) AS Equity_Last
                    FROM
                        MT4_DAILY AS A
                    WHERE
                        time = DATE_FORMAT('{fromTime:yyyy-MM-dd}' - INTERVAL 1 DAY, '%Y-%m-%d 23:59:59')) AS Q
                    ON
                        P.Login = Q.Login) AS H"
        );

        var pnls = await dbContext.Database.SqlQuery<MtPnl>(sql).ToListAsync();

        return pnls ?? new List<MtPnl>();
    }

    public async Task<List<MtFee>> GetFees(string databaseName)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);
        var serverName = ServerNameMap.TryGetValue(databaseName, out var name) ? name : "MT4-1";

        await using var dbContext = new Mt4ReportingDbContext(connectionString);
        var sql = FormattableStringFactory.Create(
            $@"            
            SELECT 
                '{serverName}' AS `Server`,
                U.login AS `Login`,
                FORMAT(SUM(CASE WHEN T.CMD = 0 THEN T.VOLUME/100 ELSE -T.VOLUME/100 END),2) AS 'NetPositions',
                SUM(T.`Swaps`) * 
                    (CASE 
                        WHEN RIGHT(U.`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(U.`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(U.`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(U.`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(U.`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(U.`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(U.`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(U.`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) AS `Swaps`,
                SUM(T.commission) * 
                    (CASE 
                        WHEN RIGHT(U.`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(U.`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(U.`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(U.`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(U.`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(U.`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(U.`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(U.`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) AS Commission,
                IFNULL(SUM(
                    CASE 
                        WHEN T.`comment` LIKE 'DIV%' 
                        THEN T.profit 
                    END
                ), 0) * 
                    (CASE 
                        WHEN RIGHT(U.`group`, 3) = 'USD' THEN 1 
                        WHEN RIGHT(U.`group`, 3) = 'NZD' THEN 0.56045
                        WHEN RIGHT(U.`group`, 3) = 'EUR' THEN 1.04130
                        WHEN RIGHT(U.`group`, 3) = 'GBP' THEN 1.26071
                        WHEN RIGHT(U.`group`, 3) = 'CAD' THEN 0.69261
                        WHEN RIGHT(U.`group`, 3) = 'SGD' THEN 0.74147
                        WHEN RIGHT(U.`group`, 3) = 'CHF' THEN 1.10820
                        WHEN RIGHT(U.`group`, 3) = 'AUD' THEN 0.62191
                        ELSE 1
                    END) AS `Dividend`
            FROM 
                MT4_TRADES AS T
            INNER JOIN 
                MT4_USERS AS U ON T.LOGIN = U.LOGIN
            WHERE 
                U.`GROUP` REGEXP '^D_*'
                and T.cmd in (0,1)
                AND T.CLOSE_TIME < '1971-01-01'
            GROUP BY 
                U.login"
        );

        var fees = await dbContext.Database.SqlQuery<MtFee>(sql).ToListAsync();

        return fees ?? new List<MtFee>();
    }
}
