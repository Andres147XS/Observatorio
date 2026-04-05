namespace Observatorio.Models;

public class EstadoObservatorioVm
{
    public bool Abierto { get; set; }
    public string Temperatura { get; set; } = string.Empty;
    public string Nubosidad { get; set; } = string.Empty;
    public string Viento { get; set; } = string.Empty;
    public string VientoDireccion { get; set; } = string.Empty;
    public string Condicion { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public string UltimaActualizacionTexto { get; set; } = string.Empty;
}
