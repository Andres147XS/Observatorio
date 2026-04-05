using ObservatorioITM.Domain.Entities;
using System.Threading.Tasks;

namespace ObservatorioITM.Domain.Interfaces.Repositories;

public interface IAtmosphericConditionRepository : IGenericRepository<AtmosphericCondition>
{
    Task<AtmosphericCondition?> GetLatestAsync();
    Task<IEnumerable<AtmosphericCondition>> GetByDateRangeAsync(DateTime start, DateTime end);
}