using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Repositories;

namespace Blueberry.Prism.Api.Application.Services;

public class InterestRateConfigurationService : IInterestRateConfigurationService
{
    private readonly IInterestRateConfigurationRepository _repository;
    private static readonly TimeZoneInfo GmtPlus3 = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time"); // Server timezone

    public InterestRateConfigurationService(IInterestRateConfigurationRepository repository)
    {
        _repository = repository;
    }

    private DateOnly ConvertToGmtPlus3(DateOnly date)
    {
        var dateTime = date.ToDateTime(TimeOnly.MinValue);
        var gmtPlus3DateTime = TimeZoneInfo.ConvertTime(dateTime, GmtPlus3);
        return DateOnly.FromDateTime(gmtPlus3DateTime);
    }

    private DateOnly ConvertFromGmtPlus3(DateOnly date)
    {
        var dateTime = date.ToDateTime(TimeOnly.MinValue);
        var utcDateTime = TimeZoneInfo.ConvertTime(dateTime, GmtPlus3, TimeZoneInfo.Utc);
        return DateOnly.FromDateTime(utcDateTime);
    }

    private DateOnly GetTodayGmtPlus3()
    {
        var utcNow = DateTime.UtcNow;
        var gmtPlus3Now = TimeZoneInfo.ConvertTime(utcNow, GmtPlus3);
        return DateOnly.FromDateTime(gmtPlus3Now);
    }

    public async Task<InterestRateConfiguration?> GetById(Guid id)
    {
        var config = await _repository.GetById(id);
        if (config != null)
        {
            config.EffectiveFrom = ConvertFromGmtPlus3(config.EffectiveFrom);
            if (config.EffectiveUntil.HasValue)
            {
                config.EffectiveUntil = ConvertFromGmtPlus3(config.EffectiveUntil.Value);
            }
        }
        return config;
    }

    public async Task<IEnumerable<InterestRateConfiguration>> GetAllActive()
    {
        var today = GetTodayGmtPlus3();
        var configs = await _repository.GetAll();
        return configs
            .Where(config => config.EffectiveUntil == null || config.EffectiveUntil > today)
            .Select(config =>
            {
                config.EffectiveFrom = ConvertFromGmtPlus3(config.EffectiveFrom);
                if (config.EffectiveUntil.HasValue)
                {
                    config.EffectiveUntil = ConvertFromGmtPlus3(config.EffectiveUntil.Value);
                }
                return config;
            });
    }

    public async Task<IEnumerable<InterestRateConfiguration>> GetAll()
    {
        var configs = await _repository.GetAll();
        return configs.Select(config =>
        {
            config.EffectiveFrom = ConvertFromGmtPlus3(config.EffectiveFrom);
            if (config.EffectiveUntil.HasValue)
            {
                config.EffectiveUntil = ConvertFromGmtPlus3(config.EffectiveUntil.Value);
            }
            return config;
        });
    }

    public async Task<IEnumerable<InterestRateConfiguration>> GetBySpreadGroup(string spreadGroup, bool includeExpired = false)
    {
        var configs = await _repository.GetBySpreadGroup(spreadGroup);
        var filteredConfigs = configs;
        
        if (!includeExpired)
        {
            var today = GetTodayGmtPlus3();
            filteredConfigs = configs.Where(config => config.EffectiveUntil == null || config.EffectiveUntil > today);
        }

        return filteredConfigs.Select(config =>
        {
            config.EffectiveFrom = ConvertFromGmtPlus3(config.EffectiveFrom);
            if (config.EffectiveUntil.HasValue)
            {
                config.EffectiveUntil = ConvertFromGmtPlus3(config.EffectiveUntil.Value);
            }
            return config;
        });
    }


    public async Task<InterestRateConfiguration> Create(InterestRateConfiguration configuration)
    {
        configuration.EffectiveFrom = ConvertToGmtPlus3(configuration.EffectiveFrom);
        if (configuration.EffectiveUntil.HasValue)
        {
            configuration.EffectiveUntil = ConvertToGmtPlus3(configuration.EffectiveUntil.Value);
        }

        if (configuration.EffectiveUntil.HasValue && configuration.EffectiveUntil.Value <= configuration.EffectiveFrom)
        {
            throw new InvalidOperationException("EffectiveUntil date must be after EffectiveFrom date");
        }

        var existingConfigs = await _repository.GetBySpreadGroup(configuration.SpreadGroup);
        var today = GetTodayGmtPlus3();
        if (existingConfigs.Any(x => x.EffectiveUntil == null || x.EffectiveUntil > today))
        {
            throw new InvalidOperationException($"There is already an active configuration for spread group {configuration.SpreadGroup}");
        }

        var maxEffectiveUntil = await _repository.GetMaxEffectiveUntilForSpreadGroup(configuration.SpreadGroup);
        if (maxEffectiveUntil.HasValue && configuration.EffectiveFrom <= maxEffectiveUntil.Value)
        {
            throw new InvalidOperationException($"EffectiveFrom date must be greater than the last EffectiveUntil date ({maxEffectiveUntil.Value})");
        }

        return await _repository.Create(configuration);
    }


    public async Task<InterestRateConfiguration> Update(InterestRateConfiguration configuration)
    {
        var existingConfig = await _repository.GetById(configuration.Id);
        if (existingConfig == null)
        {
            throw new KeyNotFoundException($"Configuration with ID {configuration.Id} not found");
        }

        configuration.EffectiveFrom = ConvertToGmtPlus3(configuration.EffectiveFrom);
        if (configuration.EffectiveUntil.HasValue)
        {
            configuration.EffectiveUntil = ConvertToGmtPlus3(configuration.EffectiveUntil.Value);
        }

        if (configuration.EffectiveUntil == null)
        {
            var activeConfigs = await _repository.GetBySpreadGroup(configuration.SpreadGroup);
            var today = GetTodayGmtPlus3();
            if (activeConfigs.Any(x => (x.EffectiveUntil == null || x.EffectiveUntil > today) && x.Id != configuration.Id))
            {
                throw new InvalidOperationException($"There is already an active configuration for spread group {configuration.SpreadGroup}");
            }
        }

        var maxEffectiveUntil = await _repository.GetMaxEffectiveUntilForSpreadGroup(configuration.SpreadGroup);
        if (maxEffectiveUntil.HasValue && configuration.EffectiveFrom <= maxEffectiveUntil.Value)
        {
            throw new InvalidOperationException($"EffectiveFrom date must be greater than the last EffectiveUntil date ({maxEffectiveUntil.Value})");
        }

        return await _repository.Update(configuration);
    }

    public async Task Delete(Guid id)
    {
        var configuration = await _repository.GetById(id);
        if (configuration != null)
        {
            var yesterday = GetTodayGmtPlus3().AddDays(-1);
            configuration.EffectiveUntil = yesterday;
            await _repository.Update(configuration);
        }
    }
} 