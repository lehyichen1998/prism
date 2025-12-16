using System.Runtime.CompilerServices;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt4;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class Mt4PositionsRepository : IMt4PositionsRepository
{
    private readonly ReportingServerResolver _serverResolver;

    public Mt4PositionsRepository(ReportingServerResolver serverResolver)
    {
        _serverResolver = serverResolver;
    }

    public async Task<List<MtPosition>> GetNetPositions(string databaseName)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);

        await using var dbContext = new Mt4ReportingDbContext(connectionString);
        var sql = FormattableStringFactory.Create(
            $@"
            SELECT
                '{databaseName}' AS Server,
                SUBSTRING_INDEX(T.SYMBOL, '.', 1) AS Symbol,
                format(SUM(CASE WHEN T.CMD = 0 THEN T.VOLUME/100 ELSE 0 END),2) AS 'Buy',
                format(SUM(CASE WHEN T.CMD = 1 THEN T.VOLUME/100 ELSE 0 END),2) AS 'Sell',
                format(SUM(CASE WHEN T.CMD = 0 THEN T.VOLUME/100 ELSE -T.VOLUME/100 END), 2) AS 'NetPosition'
            FROM
                MT4_TRADES AS T
            INNER JOIN
                MT4_USERS AS U ON T.LOGIN = U.LOGIN
            WHERE
                U.`GROUP` REGEXP '^D_*'
                AND T.cmd in (0,1)
                AND T.CLOSE_TIME < '1971-01-01'
            GROUP BY Symbol   
        "
        );

        var positions = await dbContext.Database.SqlQuery<MtPosition>(sql).ToListAsync();

        return positions ?? new List<MtPosition>();
    }
}
