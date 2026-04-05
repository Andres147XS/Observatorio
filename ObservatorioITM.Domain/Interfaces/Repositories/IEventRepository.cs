using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Enums;

namespace ObservatorioITM.Domain.Interfaces.Repositories;

public interface IEventRepository : IGenericRepository<AstronomyEvent>
{
    Task<IEnumerable<AstronomyEvent>> GetByStatusAsync(EventStatus status);
    Task<IEnumerable<AstronomyEvent>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<IEnumerable<AstronomyEvent>> GetByCreatorAsync(int userId);
    Task<AstronomyEvent?> GetByIdWithUsersAsync(int id);
}