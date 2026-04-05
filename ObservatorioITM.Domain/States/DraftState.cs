using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces;
using System;

namespace ObservatorioITM.Domain.States;

//Evento en borradores
public class DraftState : IEventState
{
    public bool CanBePublished => true; //Si está en borradores se puede publicar
    public bool CanBeCancelled => true; //Se puede cancelar
    public bool CanBeEdited => true; //Se puede editar

    public async Task Publish(AstronomyEvent astronomyEvent, User reviewer, AtmosphericCondition? conditions)
    {
        //Validar que quien publica es docente o admin
        if (reviewer.Role != Enums.UserRole.Teacher && reviewer.Role != Enums.UserRole.Admin)
            throw new InvalidOperationException("Sólo Docentes O Administradores Pueden Publicar Eventos");

        //Validar que hay condiciones favorables
        if (conditions == null || !conditions.IsFavorable)
            throw new InvalidOperationException("No Se Puede Publicar El Evento Porque Las Condiciones Atmosféricas No Son Favorables");

        astronomyEvent.Status = Enums.EventStatus.Published;
        astronomyEvent.State = new PublishedState();
        astronomyEvent.ReviewedByUserId = reviewer.Id;
        astronomyEvent.ReviewedAt = DateTime.UtcNow;
        astronomyEvent.RejectionReason = null;
        await Task.CompletedTask;
    }

    public async Task Cancel(AstronomyEvent astronomyEvent, string reason)
    {
        astronomyEvent.Status = Enums.EventStatus.Cancelled;
        astronomyEvent.State = new CancelledState();
        astronomyEvent.RejectionReason = reason;

        await Task.CompletedTask;
    }

    public async Task Edit(AstronomyEvent astronomyEvent)
    {
        //Validamos que no esté nulo
        if (astronomyEvent == null)
            throw new ArgumentNullException(nameof(astronomyEvent));

        await Task.CompletedTask;
    }
}