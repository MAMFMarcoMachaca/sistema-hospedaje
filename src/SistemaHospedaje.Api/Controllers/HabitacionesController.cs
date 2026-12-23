using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaHospedaje.Api.Data;
using SistemaHospedaje.Api.Models;

namespace SistemaHospedaje.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HabitacionesController : ControllerBase
{
    private readonly HospedajeDbContext _context;

    public HabitacionesController(HospedajeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Habitacion>>> GetHabitaciones(
        CancellationToken cancellationToken)
    {
        var habitaciones = await _context.Habitaciones
            .AsNoTracking()
            .OrderBy(h => h.Numero)
            .ToListAsync(cancellationToken);

        return Ok(habitaciones);
    }
}