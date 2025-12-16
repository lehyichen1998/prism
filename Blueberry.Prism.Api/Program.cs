using System.Text.Json.Serialization;
using Blueberry.Prism.Api.Config;
using Blueberry.Prism.Api.Extensions;
using Blueberry.Prism.Api.Infrastructure.Clients.Isam;
using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Extensions;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Extensions;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Extensions;
using Blueberry.Prism.Api.Infrastructure.Clients.Slack;
using Blueberry.Prism.Api.Infrastructure.Clients.Webscraper.Extensions;
using Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;
using Blueberry.Prism.Api.Middleware;
using Blueberry.Prism.Data.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAllSecrets();

builder.Services.Configure<Auth0Config>(builder.Configuration.GetSection(nameof(Auth0Config)));
builder.Services.Configure<SlackSettings>(builder.Configuration.GetSection("Secrets"));
builder.Services.Configure<IsamSettings>(builder.Configuration.GetSection("Secrets"));
builder.Services.Configure<OneZero26DSettings>(builder.Configuration.GetSection("Secrets"));
builder.Services.AddTransient<ExceptionHandlerMiddleware>();
builder.Services.AddPrismAuthentication(builder.Configuration);
builder.Services.AddPrismDbServices();
builder.Services.AddPrismServices();
builder.Services.AddMt4ApiClient(builder.Configuration);
builder.Services.AddIsamApiClient(builder.Configuration);
builder.Services.AddWebscraperClient(builder.Configuration);
builder.Services.AddOneZero26DApiClient(builder.Configuration);
builder.Services.AddBlueberryWebhookVerification(builder.Configuration);
builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())
    );
builder.Services.AddSingleton<ISlackClient, SlackClient>();

builder.Services.AddHealthChecks();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Logging.AddDatadogLogging(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseHealthChecks("/health");
app.UseAuthorization();
app.UseBlueberryWebhookVerification();
app.MapControllers();
app.Run();
