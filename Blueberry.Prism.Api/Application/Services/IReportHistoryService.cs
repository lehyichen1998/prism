using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Services;

public interface IReportHistoryService
{
    Task<ReportHistoryDto?> GetReportHistory(
        DateOnly date,
        ReportHistoryType reportType = ReportHistoryType.SwapHistory
    );
    Task UpsertReportHistory(
        DateOnly date,
        UpdateReportHistoryForm form,
        ReportHistoryType reportType = ReportHistoryType.SwapHistory
    );
    Task<ReportHistoryDto> CreateReportHistory(AddReportHistoryForm form);
}
