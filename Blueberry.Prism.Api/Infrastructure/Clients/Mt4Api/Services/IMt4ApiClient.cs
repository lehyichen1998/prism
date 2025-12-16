namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Services;

public interface IMt4ApiClient
{
    public Task<HttpResponseMessage> Get(string uri);
    public Task<HttpResponseMessage> Post<T>(string uri, T body);
    public Task<HttpResponseMessage> Patch<T>(string uri, T body);
    public Task<HttpResponseMessage> Delete(string uri);
}
