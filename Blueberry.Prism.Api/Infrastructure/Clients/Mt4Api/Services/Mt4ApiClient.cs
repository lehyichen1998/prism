namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Services;

public class Mt4ApiClient : IMt4ApiClient
{
    private readonly HttpClient _httpClient;

    public Mt4ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> Get(string uri)
    {
        return await _httpClient.GetAsync(uri);
    }

    public async Task<HttpResponseMessage> Post<T>(string uri, T body)
    {
        return await _httpClient.PostAsJsonAsync(uri, body);
    }

    public async Task<HttpResponseMessage> Patch<T>(string uri, T body)
    {
        return await _httpClient.PatchAsJsonAsync(uri, body);
    }

    public async Task<HttpResponseMessage> Delete(string uri)
    {
        return await _httpClient.DeleteAsync(uri);
    }
}
