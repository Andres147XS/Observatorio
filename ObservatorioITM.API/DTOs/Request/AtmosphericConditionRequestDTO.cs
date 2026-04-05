namespace ObservatorioITM.API.DTOs.Request;

public class AtmosphericConditionRequestDTO
{
    public DateTime Timestamp { get; set; }
    public int CloudCover { get; set; }      // 0-100%
    public int Humidity { get; set; }        // 0-100%
    public double Temperature { get; set; }  // °C
    public int WindSpeed { get; set; }       // km/h
    public string SkyCondition { get; set; } = string.Empty;
}