using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Dtos;

public class ScopeMarketsEodReportDto : EodReportDto
{
    public string? Date { get; set; }
}
