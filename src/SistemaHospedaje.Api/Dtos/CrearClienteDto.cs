using System.ComponentModel.DataAnnotations;

namespace SistemaHospedaje.Api.Dtos;

public class CrearClienteDto
{
    [Required]
    [StringLength(60)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Documento { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }
}