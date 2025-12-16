using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Blueberry.Prism.Shared.Facade;

namespace Blueberry.Prism.PriceAlert;

public class PriceStatusAlertService: BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    IOptionsMonitor<PriceAlertWorkerSettings> _settingsMonitor;
    private readonly ILogger<PriceStatusAlertService> _logger;
    public PriceStatusAlertService(
        IServiceScopeFactory serviceScopeFactory,
        IOptionsMonitor<PriceAlertWorkerSettings> settingsMonitor,
        ILogger<PriceStatusAlertService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _settingsMonitor = settingsMonitor;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {           
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
               if (_settingsMonitor.CurrentValue.Enabled &&
                   !string.IsNullOrEmpty(_settingsMonitor.CurrentValue.SlackTeamChannel))
               {
                    var today = DateTime.Today.DayOfWeek;
                    if (today == DayOfWeek.Saturday || today == DayOfWeek.Sunday)
                    {
                        _logger.LogInformation("PriceStatusAlertService is stopped because it is Weekend today");
                        await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
                        continue;
                    }
                    _logger.LogInformation("PriceStatusAlertService is starting");

                    using var scope = _serviceScopeFactory.CreateScope();
                    var tradingPriceFacade = scope.ServiceProvider.GetRequiredService<ITradingPriceFacade>();
                    await tradingPriceFacade.CheckPricesStatus(_settingsMonitor.CurrentValue.SlackTeamChannel);
                }
                else { 
                    _logger.LogInformation($"PriceAlertWorkerSettings:PriceAlert is set to {_settingsMonitor.CurrentValue.Enabled} " +
                        $"and PriceAlertWorkerSettings:SlackTeamChannel is {_settingsMonitor.CurrentValue.SlackTeamChannel}");
                }                    
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error checking price status: {Message}", e.Message);
            }

            int timeInterval = _settingsMonitor.CurrentValue.TimeIntervalInSeconds < 1
                            ? 10 : _settingsMonitor.CurrentValue.TimeIntervalInSeconds;

            await Task.Delay(TimeSpan.FromSeconds(timeInterval), stoppingToken);
        }
    }
}
