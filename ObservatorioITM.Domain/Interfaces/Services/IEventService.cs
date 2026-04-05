using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Enums;

namespace ObservatorioITM.Domain.Interfaces.Services;

public interface IEventService
{
    //CRUD 
    Task<IEnumerable<AstronomyEvent>> GetAllEventsAsync();
    Task<AstronomyEvent?> GetEventByIdAsync(int id);
    Task<AstronomyEvent> ProposeEventAsync(AstronomyEvent astronomyEvent, int proposerUserId);
    Task EditEventAsync(int eventId, AstronomyEvent updatedEvent);
    Task DeleteEventAsync(int id);

    //Acciones de estado con el state
    Task PublishEventAsync(int eventId, int reviewerUserId);
    Task CancelEventAsync(int eventId, string reason, int cancellerUserId);

    //Consultas 
    Task<IEnumerable<AstronomyEvent>> GetEventsByStatusAsync(EventStatus status);
    Task<IEnumerable<AstronomyEvent>> GetUpcomingEventsAsync();
}