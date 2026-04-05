using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces;
using System;

namespace ObservatorioITM.Domain.States;

//Evento cancelado
public class CancelledState : IEventState
{
    public bool CanBePublished => false;
    public bool CanBeCancelled => false;
    public bool CanBeEdited => false;

    public async Task Publish(AstronomyEvent astronomyEvent, User reviewer, AtmosphericCondition? conditions)
    {
        throw new InvalidOperationException("No Se Puede Publicar Un Evento Cancelado");
    }

    public async Task Cancel(AstronomyEvent astronomyEvent, string reason)
    {
        throw new InvalidOperationException("El Evento Ya Está Cancelado");
    }

    public async Task Edit(AstronomyEvent astronomyEvent)
    {
        throw new InvalidOperationException("No Se Puede Editar Un Evento Cancelado");
    }
}