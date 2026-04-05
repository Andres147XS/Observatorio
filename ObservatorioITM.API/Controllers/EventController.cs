using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ObservatorioITM.API.DTOs.Request;
using ObservatorioITM.API.DTOs.Response;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Enums;
using ObservatorioITM.Domain.Interfaces.Services;

namespace ObservatorioITM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly IMapper _mapper;
    private readonly ILogger<EventController> _logger;

    public EventController(
        IEventService eventService,
        IMapper mapper,
        ILogger<EventController> logger)
    {
        _eventService = eventService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Obtener todos los eventos
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventResponseDTO>>> GetAll()
    {
        var events = await _eventService.GetAllEventsAsync();
        var eventsDto = _mapper.Map<IEnumerable<EventResponseDTO>>(events);
        return Ok(eventsDto);
    }

    /// <summary>
    /// Obtener evento por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<EventResponseDTO>> GetById(int id)
    {
        var eventItem = await _eventService.GetEventByIdAsync(id);

        if (eventItem == null)
            return NotFound(new { message = $"Evento Con ID {id} No Encontrado" });

        var eventDto = _mapper.Map<EventResponseDTO>(eventItem);
        return Ok(eventDto);
    }

    /// <summary>
    /// Obtener eventos por estado (Draft, Published, Cancelled)
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<EventResponseDTO>>> GetByStatus(string status)
    {
        if (!Enum.TryParse<EventStatus>(status, true, out var eventStatus))
            return BadRequest(new { message = "Estado Inválido. Valores: Borrador, Publicado, Cancelado" });

        var events = await _eventService.GetEventsByStatusAsync(eventStatus);
        var eventsDto = _mapper.Map<IEnumerable<EventResponseDTO>>(events);
        return Ok(eventsDto);
    }

    /// <summary>
    /// Obtener eventos próximos (futuros y publicados)
    /// </summary>
    [HttpGet("upcoming")]
    public async Task<ActionResult<IEnumerable<EventResponseDTO>>> GetUpcoming()
    {
        var events = await _eventService.GetUpcomingEventsAsync();
        var eventsDto = _mapper.Map<IEnumerable<EventResponseDTO>>(events);
        return Ok(eventsDto);
    }

    /// <summary>
    /// Proponer un nuevo evento (semillerista o docente)
    /// </summary>
    [HttpPost("propose/{proposerUserId}")]
    public async Task<ActionResult<EventResponseDTO>> Propose(int proposerUserId, EventRequestDTO dto)
    {
        try
        {
            var eventItem = _mapper.Map<AstronomyEvent>(dto);
            var created = await _eventService.ProposeEventAsync(eventItem, proposerUserId);
            var responseDto = _mapper.Map<EventResponseDTO>(created);

            return CreatedAtAction(nameof(GetById), new { id = responseDto.Id }, responseDto);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Publicar un evento (docente o administrador) - usa patrón STATE
    /// </summary>
    [HttpPost("{eventId}/publish")]
    public async Task<ActionResult> Publish(int eventId, EventPublishDTO dto)
    {
        try
        {
            await _eventService.PublishEventAsync(eventId, dto.ReviewerUserId);
            return Ok(new { message = "Evento Publicado Exitosamente" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Cancelar un evento - usa patrón STATE
    /// </summary>
    [HttpPost("{eventId}/cancel")]
    public async Task<ActionResult> Cancel(int eventId, EventCancelDTO dto)
    {
        try
        {
            await _eventService.CancelEventAsync(eventId, dto.Reason, dto.CancellerUserId);
            return Ok(new { message = "Evento Cancelado Exitosamente" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Editar un evento (solo si está en borrador)
    /// </summary>
    [HttpPut("{eventId}")]
    public async Task<ActionResult> Update(int eventId, EventRequestDTO dto)
    {
        try
        {
            var eventItem = _mapper.Map<AstronomyEvent>(dto);
            await _eventService.EditEventAsync(eventId, eventItem);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Eliminar un evento (solo si está en borrador)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _eventService.DeleteEventAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}