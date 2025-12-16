using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Adapters;

public interface ILiquidityABookAdapter
{
    public Task<List<ABookRecordDto>> GetABookRecords();
}
