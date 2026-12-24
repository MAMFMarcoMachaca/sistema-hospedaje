using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using SistemaHospedaje.Api.Data;
using SistemaHospedaje.Api.Dtos;
using SistemaHospedaje.Api.Models;

namespace SistemaHospedaje.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstadiasController : ControllerBase
{
    private readonly HospedajeDbContext _context;

    public EstadiasController(HospedajeDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Estadia>> GetEstadiaPorId(
        int id, CancellationToken ct)
    {
        var estadia = await _context.Estadias
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EstadiaId == id, ct);

        if (estadia == null)
            return NotFound();

        return Ok(estadia);
    }

    [HttpPost]
    public async Task<ActionResult<Estadia>> CrearEstadia(
        CrearEstadiaDto dto, CancellationToken ct)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(ct);

        if (!await _context.Clientes.AnyAsync(
            c => c.ClienteId == dto.ClienteId, ct))
        {
            return NotFound(new
            {
                mensaje = "El cliente no existe."
            });
        }

        var habitacion = await _context.Habitaciones
            .AsNoTracking()
            .FirstOrDefaultAsync(
                h => h.HabitacionId == dto.HabitacionId, ct);

        if (habitacion == null)
        {
            return NotFound(new
            {
                mensaje = "La habitacion no existe."
            });
        }

        var actualizadas = await _context.Habitaciones
            .Where(h => h.HabitacionId == dto.HabitacionId
                && h.Estado == "Disponible"
                && h.PrecioNoche == habitacion.PrecioNoche)
            .ExecuteUpdateAsync(
                s => s.SetProperty(h => h.Estado, "Ocupada"), ct);

        if (actualizadas == 0)
        {
            return Conflict(new
            {
                mensaje = "La habitacion no esta disponible o cambio su tarifa."
            });
        }

        var estadia = new Estadia
        {
            ClienteId = dto.ClienteId,
            HabitacionId = dto.HabitacionId,
            FechaIngreso = FechaActual(),
            PrecioNoche = habitacion.PrecioNoche,
            Estado = "Activa"
        };

        _context.Estadias.Add(estadia);

        try
        {
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException sqlEx &&
            (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            return Conflict(new
            {
                mensaje = "La habitacion ya tiene una estadia activa."
            });
        }

        return CreatedAtAction(
            nameof(GetEstadiaPorId),
            new { id = estadia.EstadiaId },
            estadia);
    }

    [HttpPut("{id:int}/finalizar")]
    public async Task<ActionResult<Estadia>> FinalizarEstadia(
        int id, CancellationToken ct)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(ct);

        var estadia = await _context.Estadias
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EstadiaId == id, ct);

        if (estadia == null)
            return NotFound();

        if (estadia.Estado != "Activa")
            return Conflict(new
            {
                mensaje = "La estadia ya se encuentra finalizada."
            });

        var fechaSalida = FechaActual();

        if (fechaSalida < estadia.FechaIngreso)
            return Conflict(new
            {
                mensaje = "La fecha de salida no es valida."
            });

        var habitacionesActualizadas = await _context.Habitaciones
            .Where(h => h.HabitacionId == estadia.HabitacionId
                && h.Estado == "Ocupada")
            .ExecuteUpdateAsync(
                s => s.SetProperty(h => h.Estado, "Disponible"), ct);

        if (habitacionesActualizadas == 0)
            return Conflict(new
            {
                mensaje = "El estado de la habitacion no es valido."
            });

        var estadiasActualizadas = await _context.Estadias
            .Where(e => e.EstadiaId == id && e.Estado == "Activa")
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Estado, "Finalizada")
                .SetProperty(e => e.FechaSalida, (DateTime?)fechaSalida),
                ct);

        if (estadiasActualizadas == 0)
            return Conflict();

        await transaction.CommitAsync(ct);

        estadia.Estado = "Finalizada";
        estadia.FechaSalida = fechaSalida;

        return Ok(estadia);
    }

    private static DateTime FechaActual()
    {
        var ahora = DateTime.Now;

        return new DateTime(ahora.Year, ahora.Month, ahora.Day,
            ahora.Hour, ahora.Minute, ahora.Second);
    }
}
