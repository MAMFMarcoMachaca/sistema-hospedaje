namespace SistemaHospedaje.Api.Models;

public class Estadia
{
    public int EstadiaId { get; set; }
    public int ClienteId { get; set; }
    public int HabitacionId { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaSalida { get; set; }
    public decimal PrecioNoche { get; set; }
    public string Estado { get; set; } = string.Empty;
}
