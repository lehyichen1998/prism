using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class InterestRateConfigurationRepository : IInterestRateConfigurationRepository
{
    private readonly PrismDbContext _context;

    public InterestRateConfigurationRepository(PrismDbContext context)
    {
        _context = context;
    }

    public async Task<InterestRateConfiguration?> GetById(Guid id)
    {
        return await _context.InterestRateConfigurations.FindAsync(id);
    }

    public async Task<IEnumerable<InterestRateConfiguration>> GetAll()
    {
        return await _context.InterestRateConfigurations.ToListAsync();
    }

    public async Task<IEnumerable<InterestRateConfiguration>> GetBySpreadGroup(string spreadGroup)
    {
        return await _context.InterestRateConfigurations
            .Where(x => x.SpreadGroup == spreadGroup)
            .ToListAsync();
    }

    public async Task<InterestRateConfiguration> Create(InterestRateConfiguration configuration)
    {
        await _context.InterestRateConfigurations.AddAsync(configuration);
        await _context.SaveChangesAsync();
        return configuration;
    }

    public async Task<InterestRateConfiguration> Update(InterestRateConfiguration configuration)
    {
        _context.InterestRateConfigurations.Update(configuration);
        await _context.SaveChangesAsync();
        return configuration;
    }


    public async Task<DateOnly?> GetMaxEffectiveUntilForSpreadGroup(string spreadGroup)
    {
        return await _context.InterestRateConfigurations
            .Where(x => x.SpreadGroup == spreadGroup && x.EffectiveUntil != null)
            .Select(x => x.EffectiveUntil)
            .DefaultIfEmpty()
            .MaxAsync();
    }

} 