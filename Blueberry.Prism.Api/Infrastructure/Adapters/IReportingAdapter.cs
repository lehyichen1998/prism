using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Adapters;

public interface IReportingAdapter
{
    public Task<EodReportDto?> GetEodReport(DateTime fromTime, DateTime toTime);
}
