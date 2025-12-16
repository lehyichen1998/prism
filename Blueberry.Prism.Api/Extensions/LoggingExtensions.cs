using System.Reflection;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Sinks.Datadog.Logs;

namespace Blueberry.Prism.Api.Extensions;

public static class LoggingExtensions
{
    public static ILoggingBuilder AddDatadogLogging(this ILoggingBuilder builder, IConfiguration configuration)
    {
        builder.ClearProviders();

        var config = new LoggerConfiguration();
        
        var isLocal = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Local";

        if (isLocal)
            config = config.WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
            );
        else
            config = config
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .WriteTo.Console(new JsonFormatter(renderMessage: true));
        
        var ddApiKey = Environment.GetEnvironmentVariable("DD_API_KEY");

        if (string.IsNullOrEmpty(ddApiKey))
            ddApiKey = configuration?.GetValue<string>("DD_API_KEY");

        if (!string.IsNullOrEmpty(ddApiKey))
        {
            var ddEnv = Environment.GetEnvironmentVariable("DD_ENV");

            if (!string.IsNullOrEmpty(ddEnv))
                config.Enrich.WithProperty("Environment", ddEnv);

            var serviceName = Assembly.GetCallingAssembly().GetName().Name;

            config = config.WriteTo.DatadogLogs(
                apiKey: ddApiKey,
                service: serviceName ?? "",
                source: "csharp",
                tags: new[] { $"env:{ddEnv}" },
                formatter: new DatadogJsonFormatter()
            );
        }
        
        var logger = config.CreateLogger();
        builder.AddSerilog(logger);
        Log.Logger = logger;

        return builder;
    }
}