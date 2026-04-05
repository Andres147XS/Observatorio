using Microsoft.Extensions.Logging;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces.Repositories;
using ObservatorioITM.Domain.Interfaces.Services;

namespace ObservatorioITM.Domain.Services;

public class AtmosphericConditionService : IAtmosphericConditionService
{
    private readonly IAtmosphericConditionRepository _conditionRepository;
    private readonly ILogger<AtmosphericConditionService> _logger;
    private readonly Random _random;

    public AtmosphericConditionService(
        IAtmosphericConditionRepository conditionRepository,
        ILogger<AtmosphericConditionService> logger)
    {
        _conditionRepository = conditionRepository;
        _logger = logger;
        _random = new Random(); 
    }

    public async Task<IEnumerable<AtmosphericCondition>> GetAllConditionsAsync()
    {
        _logger.LogInformation("Obteniendo Todas Las Condiciones Atmosféricas");
        return await _conditionRepository.GetAllAsync();
    }

    public async Task<AtmosphericCondition?> GetLatestConditionAsync()
    {
        _logger.LogInformation("Obteniendo La Condición Atmosférica Más Reciente");
        return await _conditionRepository.GetLatestAsync();
    }

    public async Task<AtmosphericCondition> CreateConditionAsync(AtmosphericCondition condition)
    {
        condition.IsFavorable = CalculateIsFavorable(condition);
        condition.Timestamp = DateTime.UtcNow;

        _logger.LogInformation("Creando condición atmosférica: CloudCover={CloudCover}, Humidity={Humidity}",
            condition.CloudCover, condition.Humidity);

        return await _conditionRepository.CreateAsync(condition);
    }

    public async Task<AtmosphericCondition> SimulateCurrentConditionsAsync()
    {
        //Simular datos 
        var condition = new AtmosphericCondition
        {
            Timestamp = DateTime.UtcNow,
            CloudCover = _random.Next(0, 101),           
            Humidity = _random.Next(40, 96),             
            Temperature = Math.Round(_random.NextDouble() * 15 + 12, 1), 
            WindSpeed = _random.Next(0, 41),             
            SkyCondition = GenerateSkyCondition()
        };

        condition.IsFavorable = CalculateIsFavorable(condition);

        _logger.LogInformation("Condiciones Simuladas: {IsFavorable}, Nubosidad: {CloudCover}%, Humedad: {Humidity}%",
            condition.IsFavorable ? "Favorables" : "No Favorables",
            condition.CloudCover,
            condition.Humidity);

        return await CreateConditionAsync(condition);
    }

    public async Task<bool> AreConditionsFavorableAsync()
    {
        var latest = await _conditionRepository.GetLatestAsync();
        if (latest == null)
        {
            // Si no hay datos, simulamos
            _logger.LogWarning("No Hay Condiciones Registradas, Simulando Nuevas...");
            var simulated = await SimulateCurrentConditionsAsync();
            return simulated.IsFavorable;
        }

        return latest.IsFavorable;
    }

    //Método para calcular si las condiciones son favorables o no
    private bool CalculateIsFavorable(AtmosphericCondition condition)
    {
        //Criterio para ver si es favorable o no (Inventado)
        var isFavorable = condition.CloudCover < 30 &&      // Menos de 30% nubosidad
                          condition.Humidity < 80 &&        // Menos de 80% humedad
                          condition.WindSpeed < 30 &&       // Menos de 30 km/h
                          condition.Temperature > 5 &&      // Mayor a 5°C
                          condition.Temperature < 30;       // Menor a 30°C

        return isFavorable;
    }

    private string GenerateSkyCondition()
    {
        var value = _random.Next(1, 101);

        if (value <= 30)
            return "Despejado";
        else if (value <= 60)
            return "Parcialmente Nublado";
        else if (value <= 85)
            return "Nublado";
        else
            return "Lluvioso";
    }

    //Método para generar varias condiciones simuladas 
    public async Task<IEnumerable<AtmosphericCondition>> SimulateMultipleConditionsAsync(int count)
    {
        var conditions = new List<AtmosphericCondition>();

        for (int i = 0; i < count; i++)
        {
            var condition = await SimulateCurrentConditionsAsync();
            conditions.Add(condition);
            await Task.Delay(100);
        }

        return conditions;
    }
}