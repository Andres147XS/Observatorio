using ObservatorioITM.Domain.Enums;
using ObservatorioITM.Domain.Interfaces;
using System.ComponentModel.DataAnnotations.Schema; 

namespace ObservatorioITM.Domain.Entities;

public class AstronomyEvent : AuditBase
{
    //Propiedades del evento
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int? MaxAttendees { get; set; }


    //Estado del evento empieza por default en borradores
    public EventStatus Status { get; set; } = EventStatus.Draft;
    public string? RejectionReason { get; set; }


    //Relaciones y Llaves Foráneas
    public int? CreatedByUserId { get; set; }
    public User? CreatedBy { get; set; }

    public int? ReviewedByUserId { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }


    //Propiedad por si saca algún error
    [NotMapped]
    public IEventState? State { get; set; }
}