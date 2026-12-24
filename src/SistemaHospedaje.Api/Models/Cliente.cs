using System;

namespace SistemaHospedaje.Api.Models;

public class Cliente
{
    public int ClienteId { get; set; }

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Documento { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}