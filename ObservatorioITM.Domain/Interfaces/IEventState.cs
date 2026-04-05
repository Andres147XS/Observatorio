using ObservatorioITM.Domain.Entities;
using System.Threading.Tasks;

namespace ObservatorioITM.Domain.Interfaces;

public interface IEventState
{
    //Patrón de diseño STATE
    Task Publish(AstronomyEvent astronomyEvent, User reviewer, AtmosphericCondition? conditions);
    Task Cancel(AstronomyEvent astronomyEvent, string reason);
    Task Edit(AstronomyEvent astronomyEvent);

    bool CanBePublished { get; }
    bool CanBeCancelled { get; }
    bool CanBeEdited { get; }
}