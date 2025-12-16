using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Dtos;

public class AddReportHistoryForm : UpdateReportHistoryForm
{
    public DateOnly Date { get; set; }
    public ReportHistoryType ReportType { get; set; }
}
