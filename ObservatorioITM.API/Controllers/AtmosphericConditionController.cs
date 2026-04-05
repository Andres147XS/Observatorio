using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ObservatorioITM.API.DTOs.Request;
using ObservatorioITM.API.DTOs.Response;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces.Services;

namespace ObservatorioITM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AtmosphericConditionController : ControllerBase
{
    private readonly IAtmosphericConditionService _conditionService;
    private readonly IMapper _mapper;
    private readonly ILogger<AtmosphericConditionController> _logger;

    public AtmosphericConditionController(
        IAtmosphericConditionService conditionService,
        IMapper mapper,
        ILogger<AtmosphericConditionController> logger)
    {
        _conditionService = conditionService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Obtener todas las condiciones atmosféricas registradas
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AtmosphericConditionResponseDTO>>> GetAll()
    {
        var conditions = await _conditionService.GetAllConditionsAsync();
        var conditionsDto = _mapper.Map<IEnumerable<AtmosphericConditionResponseDTO>>(conditions);
        return Ok(conditionsDto);
    }

    /// <summary>
    /// Obtener la condición atmosférica más reciente
    /// </summary>
    [HttpGet("latest")]
    public async Task<ActionResult<AtmosphericConditionResponseDTO>> GetLatest()
    {
        var condition = await _conditionService.GetLatestConditionAsync();

        if (condition == null)
            return NotFound(new { message = "No Hay Condiciones Atmosféricas Registradas" });

        var conditionDto = _mapper.Map<AtmosphericConditionResponseDTO>(condition);
        return Ok(conditionDto);
    }

    /// <summary>
    /// Obtener si las condiciones actuales son favorables para observación
    /// </summary>
    [HttpGet("is-favorable")]
    public async Task<ActionResult<object>> IsFavorable()
    {
        var isFavorable = await _conditionService.AreConditionsFavorableAsync();
        return Ok(new
        {
            isFavorable = isFavorable,
            message = isFavorable ? "Condiciones Favorables Para Observación" : "Condiciones No Favorables Para Observación",
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Simular nuevas condiciones atmosféricas (útil para pruebas)
    /// </summary>
    [HttpPost("simulate")]
    public async Task<ActionResult<AtmosphericConditionResponseDTO>> Simulate()
    {
        var condition = await _conditionService.SimulateCurrentConditionsAsync();
        var conditionDto = _mapper.Map<AtmosphericConditionResponseDTO>(condition);

        return CreatedAtAction(nameof(GetLatest), new { }, conditionDto);
    }

    /// <summary>
    /// Crear una condición atmosférica manualmente
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AtmosphericConditionResponseDTO>> Create(AtmosphericConditionRequestDTO dto)
    {
        var condition = _mapper.Map<AtmosphericCondition>(dto);
        var created = await _conditionService.CreateConditionAsync(condition);
        var responseDto = _mapper.Map<AtmosphericConditionResponseDTO>(created);

        return CreatedAtAction(nameof(GetLatest), new { }, responseDto);
    }
}