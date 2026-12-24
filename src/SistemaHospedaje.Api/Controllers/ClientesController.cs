using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using SistemaHospedaje.Api.Data;
using SistemaHospedaje.Api.Dtos;
using SistemaHospedaje.Api.Models;

namespace SistemaHospedaje.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly HospedajeDbContext _context;

    public ClientesController(HospedajeDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cliente>> GetClientePorId(
        int id, CancellationToken cancellationToken)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.ClienteId == id, cancellationToken);

        if (cliente == null)
            return NotFound();

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> CrearCliente(
        CrearClienteDto dto,
        CancellationToken cancellationToken)
    {
        var documento = dto.Documento.Trim();

        if (await _context.Clientes.AnyAsync(
            c => c.Documento == documento, cancellationToken))
        {
            return Conflict(new
            {
                mensaje = "Ya existe un cliente con ese documento."
            });
        }

        var cliente = new Cliente
        {
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Documento = documento,
            Telefono = string.IsNullOrWhiteSpace(dto.Telefono)
                ? null
                : dto.Telefono.Trim(),
            FechaRegistro = DateTime.Now
        };

        _context.Clientes.Add(cliente);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException sqlEx &&
            (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            return Conflict(new
            {
                mensaje = "Ya existe un cliente con ese documento."
            });
        }

        return CreatedAtAction(
            nameof(GetClientePorId),
            new { id = cliente.ClienteId },
            cliente);
    }
}
