using Blueberry.Prism.Api.Config;
using Blueberry.Prism.Api.Extensions;
using Blueberry.Prism.Api.Infrastructure.Clients.Isam;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi;
using Blueberry.Prism.Api.Infrastructure.Clients.Slack;
using Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;
using Blueberry.Prism.Api.Middleware;
using Blueberry.Prism.Data.Extensions;
using Blueberry.Prism.PriceAlert;
using Blueberry_Prism.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        config.AddAllSecrets();       
    })
    .ConfigureServices((context, services) =>
    {
        services.AddHttpClient();
        services.Configure<SlackSettings>(context.Configuration.GetSection("Secrets"));
        services.Configure<PriceAlertWorkerSettings>(
            context.Configuration.GetSection("PriceAlertWorkerSettings"));

        services.AddTransient<ExceptionHandlerMiddleware>();
        services.AddPrismAuthentication(context.Configuration);
        services.AddPrismDbServices();
        services.AddPrismServices();
        services.AddPrismSharedServices();
        services.AddBlueberryWebhookVerification(context.Configuration);
        services.AddSingleton<ISlackClient, SlackClient>();

        services.AddHostedService<PriceStatusAlertService>();
    })
    .Build();

await host.RunAsync();