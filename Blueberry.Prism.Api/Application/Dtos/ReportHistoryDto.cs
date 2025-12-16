namespace Blueberry.Prism.Api.Application.Dtos;

public class ReportHistoryDto
{
    public DateOnly Date { get; set; }
    public Dictionary<string, decimal> History { get; set; } = new();
}
