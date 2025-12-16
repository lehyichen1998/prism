using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Api.Application.Services;

public interface IInterestRateConfigurationService
{
    Task<InterestRateConfiguration?> GetById(Guid id);
    Task<IEnumerable<InterestRateConfiguration>> GetAllActive();
    Task<IEnumerable<InterestRateConfiguration>> GetAll();
    Task<IEnumerable<InterestRateConfiguration>> GetBySpreadGroup(string spreadGroup, bool includeExpired = false);
    Task<InterestRateConfiguration> Create(InterestRateConfiguration configuration);
    Task<InterestRateConfiguration> Update(InterestRateConfiguration configuration);
    Task Delete(Guid id);
} 