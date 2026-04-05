namespace ObservatorioITM.API.DTOs.Request;

public class EventCancelDTO
{
    public string Reason { get; set; } = string.Empty;
    public int CancellerUserId { get; set; }
}