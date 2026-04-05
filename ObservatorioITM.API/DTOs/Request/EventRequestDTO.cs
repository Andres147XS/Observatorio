namespace ObservatorioITM.API.DTOs.Request;

public class EventRequestDTO
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int? MaxAttendees { get; set; }
}