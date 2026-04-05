using System.Net.Http;
using System.Text.Json.Nodes; // Necesario para manejo dinámico
using Observatorio.Models;

namespace Observatorio.Services;

public class EstadoService
{
    private const string Url = "https://www.meteosource.com/api/v1/free/point?place_id=Medellin&sections=current&language=en&units=metric&key=sa2qivm54ax64bpj1hgwzh5rwjnxiel36jte2yip";

    private readonly HttpClient _http = new()
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    private static EstadoObservatorioVm VmPorDefecto(string motivo) => new()
    {
        Abierto = false, // Corregido 'False' a 'false'
        Temperatura = "—",
        Nubosidad = "—",
        Condicion = "—",
        Motivo = motivo,
        UltimaActualizacionTexto = "—"
    };

    public async Task<EstadoObservatorioVm> ObtenerAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _http.GetAsync(Url, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                return VmPorDefecto($"Error de API: {response.StatusCode}");

            string jsonString = await response.Content.ReadAsStringAsync(cancellationToken);
            var node = JsonNode.Parse(jsonString);

            if (node == null || node["current"] == null)
                return VmPorDefecto("La API no retornó la sección 'current'");

            var current = node["current"]!;
            
            int cloudCover = (int?)current["cloud_cover"] ?? 100;
            bool estaAbierto = cloudCover <= 15;

            return new EstadoObservatorioVm
            {
                Abierto = estaAbierto,

                Temperatura = $"{current["temperature"]?.ToString() ?? "—"}°C",
                Nubosidad = $"{cloudCover}%",

                Viento = $"{current["wind"]?["speed"]?.ToString() ?? "0"} km/s",
                VientoDireccion = current["wind"]?["dir"]?.ToString() ?? "—",

                Condicion = current["summary"]?.ToString() ?? "—",
                Motivo = estaAbierto ? "Las condiciones son idóneas" : "Las condiciones no son las adecuadas (Mucha nubosidad)",
                UltimaActualizacionTexto = DateTime.Now.ToString("g")
            };
        }
        catch (Exception)
        {
            return VmPorDefecto("No se pudo llamar a la API. Revisa la URL o la red.");
        }
    }
}