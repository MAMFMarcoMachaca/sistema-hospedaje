using Microsoft.AspNetCore.Mvc;
using SistemaHospedaje.Api.Models;

namespace SistemaHospedaje.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HabitacionesController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Habitacion>> GetHabitaciones()
    {
        var habitaciones = new List<Habitacion>
        {
            new Habitacion
            {
                HabitacionId = 1,
                Numero=201,
                Tipo="Matrimonial",
                PrecioNoche=40.00m,
                Estado = "Disponible"
            },
            new Habitacion
            {
                HabitacionId = 2,
                Numero = 202,
                Tipo = "Simple",
                PrecioNoche = 30.00m,
                Estado = "Ocupada"
            },
            new Habitacion
            {
                HabitacionId = 3,
                Numero = 203,
                Tipo = "Doble",
                PrecioNoche = 50.00m,
                Estado = "Disponible"
            }
        };

        return Ok(habitaciones);
        
    }
}