using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Utils;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Dtos;
using Microsoft.Extensions.Options;
using Renci.SshNet;
using Renci.SshNet.Sftp;

namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Adapters;

public class OneZero26DReportingAdapter : IReportingAdapter
{
    private readonly IOptionsMonitor<OneZero26DSettings> _settings;
    private readonly IMapper _mapper;
    private readonly string _downloadPath;

    public OneZero26DReportingAdapter(IMapper mapper, IOptionsMonitor<OneZero26DSettings> settings)
    {
        _mapper = mapper;
        _settings = settings;
        _downloadPath = Path.Combine(Directory.GetCurrentDirectory(), "Downloads");
    }

    public async Task<EodReportDto?> GetEodReport(DateTime fromTime, DateTime toTime)
    {
        using var client = CreateSftpClient();
        client.Connect();

        var accountSummaryFile = GetAccountSummaryFile(client, fromTime);
        if (accountSummaryFile is null)
            return null;

        var fileName = await DownloadFile(client, accountSummaryFile);
        var records = CsvHelpers.ReadCsv<AccountSummaryReportDto>(fileName);

        if (records?.Any() != true)
            return null;

        return CreateEodReport(records);
    }

    private SftpClient CreateSftpClient() =>
        new(
            _settings.CurrentValue.OneZero26DSftpHost,
            22,
            _settings.CurrentValue.OneZero26DSftpUsername,
            _settings.CurrentValue.OneZero26DSftpPassword
        );

    private ISftpFile? GetAccountSummaryFile(SftpClient client, DateTime fromTime)
    {
        var files = new List<ISftpFile>();

        foreach (var file in client.ListDirectory("/"))
        {
            if (
                !(
                    file.Name.Contains($"AccountSummary_{fromTime:yyyyMMdd}")
                    && file.Name.EndsWith(".csv")
                )
            )
            {
                continue;
            }

            files.Add(file);
        }

        if (!files.Any())
        {
            return null;
        }

        return files.First();
    }

    private async Task<string> DownloadFile(SftpClient client, ISftpFile file)
    {
        if (!Directory.Exists(_downloadPath))
        {
            Directory.CreateDirectory(_downloadPath);
        }

        var fileName = Path.Combine(_downloadPath, file.Name);
        using var stream = client.OpenRead(file.FullName);
        using var fileStream = File.Create(fileName);
        await stream.CopyToAsync(fileStream);
        return fileName;
    }

    private EodReportDto CreateEodReport(IEnumerable<AccountSummaryReportDto> records)
    {
        var summaryReport = records.Where(r => r.Currency == "USD").Last();
        var eodReport = _mapper.Map<EodReportDto>(summaryReport);

        eodReport.NetPL = CalculateNetPL(eodReport);
        eodReport.Margin = eodReport.MarginUsed + eodReport.Balance;

        return eodReport;
    }

    private static decimal CalculateNetPL(EodReportDto report) =>
        (
            report.TradePL
            + report.Financing
            + report.Commission
            + report.AdhocFees1
            + report.AdhocFees2
        ) ?? 0;
}
