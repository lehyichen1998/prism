namespace Blueberry.Prism.Api.Application.Dtos;

public class UpdateReportHistoryForm
{
    public Dictionary<string, decimal> History { get; set; } = new();
}
