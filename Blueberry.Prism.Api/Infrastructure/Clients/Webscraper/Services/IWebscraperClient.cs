namespace Blueberry.Prism.Api.Infrastructure.Clients.Webscraper.Services;

public interface IWebscraperClient
{
    public Task<HttpResponseMessage> Post<T>(string uri, T body);
}
