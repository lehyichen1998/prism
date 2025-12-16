namespace Blueberry.Prism.Api.Infrastructure.Clients.Webscraper.Services;

public class WebscraperClient : IWebscraperClient
{
    private readonly HttpClient _httpClient;

    public WebscraperClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> Post<T>(string uri, T body)
    {
        return await _httpClient.PostAsJsonAsync(uri, body);
    }
}
