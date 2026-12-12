namespace SistemaHospedaje.Api.Models;

public class Habitacion
{
    public int HabitacionId {get;set; }
    public int Numero {get; set; }
    public string Tipo {get; set; }=string.Empty;
    public decimal PrecioNoche {get; set; }
    public string Estado {get; set; }= string.Empty;
}

