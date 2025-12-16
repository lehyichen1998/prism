using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Enums;
using Blueberry.Prism.Data.Repositories;

namespace Blueberry.Prism.Api.Application.Services;

public class ReportHistoryService : IReportHistoryService
{
    private readonly IMapper _mapper;
    private readonly IReportHistoryRepository _reportHistoryRepository;

    public ReportHistoryService(IMapper mapper, IReportHistoryRepository reportHistoryRepository)
    {
        _mapper = mapper;
        _reportHistoryRepository = reportHistoryRepository;
    }

    public async Task<ReportHistoryDto?> GetReportHistory(
        DateOnly date,
        ReportHistoryType reportType = ReportHistoryType.SwapHistory
    )
    {
        var result = await _reportHistoryRepository.FindOne(x =>
            x.Date == date && x.ReportType == reportType
        );

        if (result is null)
        {
            return null;
        }

        return _mapper.Map<ReportHistoryDto>(result);
    }

    public async Task UpsertReportHistory(
        DateOnly date,
        UpdateReportHistoryForm form,
        ReportHistoryType reportType = ReportHistoryType.SwapHistory
    )
    {
        var reportHistory = await _reportHistoryRepository.FindOne(x =>
            x.Date == date && x.ReportType == reportType
        );

        if (reportHistory == null)
        {
            var addForm = new AddReportHistoryForm
            {
                Date = date,
                ReportType = reportType,
                History = form.History,
            };

            await CreateReportHistory(addForm);
        }
        else
        {
            var updatedReportHistory = _mapper.Map(form, reportHistory);

            await _reportHistoryRepository.Update(updatedReportHistory);
        }
    }

    public async Task<ReportHistoryDto> CreateReportHistory(AddReportHistoryForm form)
    {
        var reportHistory = _mapper.Map<ReportHistory>(form);
        var result = await _reportHistoryRepository.Add(reportHistory);

        return _mapper.Map<ReportHistoryDto>(result);
    }
}
