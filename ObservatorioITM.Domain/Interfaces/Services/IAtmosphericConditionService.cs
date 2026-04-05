using ObservatorioITM.Domain.Entities;

namespace ObservatorioITM.Domain.Interfaces.Services;

public interface IAtmosphericConditionService
{
    Task<IEnumerable<AtmosphericCondition>> GetAllConditionsAsync();
    Task<AtmosphericCondition?> GetLatestConditionAsync();
    Task<AtmosphericCondition> CreateConditionAsync(AtmosphericCondition condition);
    Task<AtmosphericCondition> SimulateCurrentConditionsAsync();
    Task<bool> AreConditionsFavorableAsync();
}