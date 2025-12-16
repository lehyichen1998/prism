using System.Runtime.CompilerServices;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class Mt5PositionsRepository : IMt5PositionsRepository
{
    private readonly ReportingServerResolver _serverResolver;

    public Mt5PositionsRepository(ReportingServerResolver serverResolver)
    {
        _serverResolver = serverResolver;
    }

    public async Task<List<MtPosition>> GetNetPositions(string databaseName)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);

        await using var dbContext = new Mt5ReportingDbContext(connectionString);
        var sql = FormattableStringFactory.Create(
            $@"
            SELECT
                '{databaseName}' AS Server,
                SUBSTRING_INDEX(T.SYMBOL, '.', 1) AS Symbol,
                format(SUM(CASE WHEN T.`action` = 0 THEN T.VOLUME/10000 ELSE 0 END),2) AS 'Buy',
                format(SUM(CASE WHEN T.`action` = 1 THEN T.VOLUME/10000 ELSE 0 END),2) AS 'Sell',
                format(SUM(CASE WHEN T.`action` = 0 THEN T.VOLUME/10000 ELSE -T.VOLUME/10000 END), 2) AS 'NetPosition'
            FROM
                mt5_positions AS T
            INNER JOIN
                mt5_users AS U ON T.LOGIN = U.LOGIN
            WHERE
                U.`GROUP` like 'real\\\\D\\\\%%'
                AND U.login != 6006633
                AND T.`action` in (0,1)
            GROUP BY Symbol   
        "
        );

        var positions = await dbContext.Database.SqlQuery<MtPosition>(sql).ToListAsync();

        return positions ?? new List<MtPosition>();
    }
}
