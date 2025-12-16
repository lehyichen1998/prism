namespace Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;

public static class BlueberryWebhookExtensions
{
    public static IServiceCollection AddBlueberryWebhookVerification(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<BlueberryWebhookConfig>(
            configuration.GetSection(nameof(BlueberryWebhookConfig))
        );
        services.AddScoped<BlueberryWebhookValidator>();
        return services;
    }

    public static IApplicationBuilder UseBlueberryWebhookVerification(this IApplicationBuilder app)
    {
        return app.UseMiddleware<BlueberryWebhookValidator>();
    }
}
