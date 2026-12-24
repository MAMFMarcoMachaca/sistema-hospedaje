using System.ComponentModel.DataAnnotations;

namespace SistemaHospedaje.Api.Dtos;

public class CrearEstadiaDto
{
    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int HabitacionId { get; set; }
}
