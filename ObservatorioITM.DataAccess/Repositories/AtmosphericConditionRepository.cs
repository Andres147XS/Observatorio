using Microsoft.EntityFrameworkCore;
using ObservatorioITM.DataAccess.Context;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces.Repositories;

namespace ObservatorioITM.DataAccess.Repositories;

public class AtmosphericConditionRepository : GenericRepository<AtmosphericCondition>, IAtmosphericConditionRepository
{
    public AtmosphericConditionRepository(ObservatoryDbContext context) : base(context)
    {
    }

    public async Task<AtmosphericCondition?> GetLatestAsync()
    {
        return await _dbSet
            .OrderByDescending(c => c.Timestamp)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<AtmosphericCondition>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _dbSet
            .Where(c => c.Timestamp >= start && c.Timestamp <= end)
            .OrderBy(c => c.Timestamp)
            .ToListAsync();
    }
}