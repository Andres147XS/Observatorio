namespace ObservatorioITM.API.DTOs.Response;

public class AtmosphericConditionResponseDTO
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public int CloudCover { get; set; }
    public int Humidity { get; set; }
    public double Temperature { get; set; }
    public int WindSpeed { get; set; }
    public string SkyCondition { get; set; } = string.Empty;
    public bool IsFavorable { get; set; }
    public DateTime CreatedAt { get; set; }
}