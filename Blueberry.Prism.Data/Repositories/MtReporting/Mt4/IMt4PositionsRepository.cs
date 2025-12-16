using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Data.Repositories.MtReporting.Mt4;

public interface IMt4PositionsRepository
{
    public Task<List<MtPosition>> GetNetPositions(string databaseName);
}
