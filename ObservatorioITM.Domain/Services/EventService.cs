using Microsoft.Extensions.Logging;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Enums;
using ObservatorioITM.Domain.Interfaces;
using ObservatorioITM.Domain.Interfaces.Repositories;
using ObservatorioITM.Domain.Interfaces.Services;
using ObservatorioITM.Domain.States;

namespace ObservatorioITM.Domain.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IAtmosphericConditionRepository _conditionRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<EventService> _logger;

    public EventService(
        IEventRepository eventRepository,
        IAtmosphericConditionRepository conditionRepository,
        IUserRepository userRepository,
        ILogger<EventService> logger)
    {
        _eventRepository = eventRepository;
        _conditionRepository = conditionRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<AstronomyEvent>> GetAllEventsAsync()
    {
        _logger.LogInformation("Obteniendo Todos Los Eventos");
        return await _eventRepository.GetAllAsync();
    }

    public async Task<AstronomyEvent?> GetEventByIdAsync(int id)
    {
        _logger.LogInformation("Obteniendo Evento Con ID: {EventId}", id);
        return await _eventRepository.GetByIdWithUsersAsync(id);
    }

    public async Task<AstronomyEvent> ProposeEventAsync(AstronomyEvent astronomyEvent, int proposerUserId)
    {
        var user = await _userRepository.GetByIdAsync(proposerUserId);
        if (user == null)
            throw new KeyNotFoundException($"Usuario Con ID {proposerUserId} No Encontrado");

        // Solo semilleristas/investigadores o docentes pueden proponer
        if (user.Role != UserRole.Researcher && user.Role != UserRole.Teacher && user.Role != UserRole.Admin)
            throw new InvalidOperationException("No Tienes Permisos Para Proponer Eventos");

        astronomyEvent.Status = EventStatus.Draft;
        astronomyEvent.CreatedByUserId = proposerUserId;
        astronomyEvent.State = new DraftState();

        _logger.LogInformation("Nuevo Evento Propuesto: {Title} Por Usuario {UserId}", astronomyEvent.Title, proposerUserId);

        return await _eventRepository.CreateAsync(astronomyEvent);
    }

    public async Task PublishEventAsync(int eventId, int reviewerUserId)
    {
        var astronomyEvent = await _eventRepository.GetByIdAsync(eventId);
        if (astronomyEvent == null)
            throw new KeyNotFoundException($"Evento Con ID {eventId} No Encontrado");

        var reviewer = await _userRepository.GetByIdAsync(reviewerUserId);
        if (reviewer == null)
            throw new KeyNotFoundException($"Revisor Con ID {reviewerUserId} No Encontrado");

        //Validar que el que revisa sea docente o admin
        if (reviewer.Role != UserRole.Teacher && reviewer.Role != UserRole.Admin)
            throw new InvalidOperationException("Solo Docentes O Administradores Pueden Publicar Eventos");

        var conditions = await _conditionRepository.GetLatestAsync();

        //Usar patrón State
        if (astronomyEvent.State == null)
            astronomyEvent.State = GetStateFromStatus(astronomyEvent.Status);

        await astronomyEvent.State.Publish(astronomyEvent, reviewer, conditions);

        await _eventRepository.UpdateAsync(astronomyEvent);
        _logger.LogInformation("Evento {EventId} Publicado Por {ReviewerId}", eventId, reviewerUserId);
    }

    public async Task CancelEventAsync(int eventId, string reason, int cancellerUserId)
    {
        var astronomyEvent = await _eventRepository.GetByIdAsync(eventId);
        if (astronomyEvent == null)
            throw new KeyNotFoundException($"Evento Con ID {eventId} No Encontrado");

        var canceller = await _userRepository.GetByIdAsync(cancellerUserId);
        if (canceller == null)
            throw new KeyNotFoundException($"Usuario Con ID {cancellerUserId} No Encontrado");

        if (astronomyEvent.State == null)
            astronomyEvent.State = GetStateFromStatus(astronomyEvent.Status);

        await astronomyEvent.State.Cancel(astronomyEvent, reason);
        await _eventRepository.UpdateAsync(astronomyEvent);

        _logger.LogInformation("Evento {EventId} Cancelado Por {CancellerId}. Motivo: {Reason}", eventId, cancellerUserId, reason);
    }

    public async Task EditEventAsync(int eventId, AstronomyEvent updatedEvent)
    {
        var astronomyEvent = await _eventRepository.GetByIdAsync(eventId);
        if (astronomyEvent == null)
            throw new KeyNotFoundException($"Evento Con ID {eventId} No Encontrado");

        if (astronomyEvent.State == null)
            astronomyEvent.State = GetStateFromStatus(astronomyEvent.Status);

        await astronomyEvent.State.Edit(astronomyEvent);

        //Actualizar propiedades
        astronomyEvent.Title = updatedEvent.Title;
        astronomyEvent.Description = updatedEvent.Description;
        astronomyEvent.EventDate = updatedEvent.EventDate;
        astronomyEvent.Location = updatedEvent.Location;
        astronomyEvent.MaxAttendees = updatedEvent.MaxAttendees;

        await _eventRepository.UpdateAsync(astronomyEvent);
        _logger.LogInformation("Evento {EventId} Editado", eventId);
    }

    public async Task DeleteEventAsync(int id)
    {
        var astronomyEvent = await _eventRepository.GetByIdAsync(id);
        if (astronomyEvent == null)
            throw new KeyNotFoundException($"Evento Con ID {id} No Encontrado");

        //Sólo se pueden eliminar borradores
        if (astronomyEvent.Status != EventStatus.Draft)
            throw new InvalidOperationException("Solo Se Pueden Eliminar Eventos En Estado Borrador");

        await _eventRepository.DeleteAsync(id);
        _logger.LogInformation("Evento {EventId} Eliminado", id);
    }

    public async Task<IEnumerable<AstronomyEvent>> GetEventsByStatusAsync(EventStatus status)
    {
        _logger.LogInformation("Obteniendo Eventos Con Estado: {Status}", status);
        return await _eventRepository.GetByStatusAsync(status);
    }

    public async Task<IEnumerable<AstronomyEvent>> GetUpcomingEventsAsync()
    {
        _logger.LogInformation("Obteniendo Eventos Próximos");
        var allEvents = await _eventRepository.GetAllAsync();
        return allEvents
            .Where(e => e.EventDate >= DateTime.UtcNow && e.Status == EventStatus.Published)
            .OrderBy(e => e.EventDate);
    }


    private IEventState GetStateFromStatus(EventStatus status)
    {
        return status switch
        {
            EventStatus.Draft => new DraftState(),
            EventStatus.Published => new PublishedState(),
            EventStatus.Cancelled => new CancelledState(),
            _ => new DraftState()
        };
    }
}