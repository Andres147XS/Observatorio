using Microsoft.EntityFrameworkCore;
using ObservatorioITM.DataAccess.Context;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Enums;
using ObservatorioITM.Domain.Interfaces.Repositories;

namespace ObservatorioITM.DataAccess.Repositories;

public class EventRepository : GenericRepository<AstronomyEvent>, IEventRepository
{
    public EventRepository(ObservatoryDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AstronomyEvent>> GetByStatusAsync(EventStatus status)
    {
        return await _dbSet
            .Where(e => e.Status == status)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<AstronomyEvent>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _dbSet
            .Where(e => e.EventDate >= start && e.EventDate <= end)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<AstronomyEvent>> GetByCreatorAsync(int userId)
    {
        return await _dbSet
            .Where(e => e.CreatedByUserId == userId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<AstronomyEvent?> GetByIdWithUsersAsync(int id)
    {
        return await _dbSet
            .Include(e => e.CreatedBy)
            .Include(e => e.ReviewedBy)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}