using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Data.Repositories;

public interface IInterestRateConfigurationRepository
{
    Task<InterestRateConfiguration?> GetById(Guid id);
    Task<IEnumerable<InterestRateConfiguration>> GetAll();
    Task<IEnumerable<InterestRateConfiguration>> GetBySpreadGroup(string spreadGroup);
    Task<InterestRateConfiguration> Create(InterestRateConfiguration configuration);
    Task<InterestRateConfiguration> Update(InterestRateConfiguration configuration);
    Task<DateOnly?> GetMaxEffectiveUntilForSpreadGroup(string spreadGroup);
} 