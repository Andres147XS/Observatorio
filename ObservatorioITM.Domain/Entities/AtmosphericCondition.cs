namespace ObservatorioITM.Domain.Entities;

public class AtmosphericCondition : AuditBase
{
    //Atributos 
    public DateTime Timestamp { get; set; }
    public int CloudCover { get; set; }        //Nubosidad va de   0-100%
    public int Humidity { get; set; }          //Humedad va de   0-100%
    public double Temperature { get; set; }    //Temperatura en   °C
    public int WindSpeed { get; set; }         //Velocidades del viento en   km/h
    public string SkyCondition { get; set; } = string.Empty; //Despejado, Parcialmente Nublado, Nublado, LLuvia
    public bool IsFavorable { get; set; } //Si es favorable o no para realizar el evento
}