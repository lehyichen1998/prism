using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Data.Repositories.MtReporting.Mt5;

public interface IMt5PositionsRepository
{
    public Task<List<MtPosition>> GetNetPositions(string databaseName);
}
