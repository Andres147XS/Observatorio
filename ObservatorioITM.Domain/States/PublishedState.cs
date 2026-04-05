using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces;
using System;

namespace ObservatorioITM.Domain.States;


//Evento publicado
public class PublishedState : IEventState
{
    public bool CanBePublished => false;
    public bool CanBeCancelled => true;
    public bool CanBeEdited => false;

    public async Task Publish(AstronomyEvent astronomyEvent, User reviewer, AtmosphericCondition? conditions)
    {
        throw new InvalidOperationException("No Se Puede Publicar Un Evento Que Ya Está Publicado");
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
        throw new InvalidOperationException("No Se Puede Editar Un Evento Ya Publicado.");
    }
}