using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Services;
namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Factories;
public interface IMt5ManagerFactory
{
    public IMt5Manager Initialise();
}