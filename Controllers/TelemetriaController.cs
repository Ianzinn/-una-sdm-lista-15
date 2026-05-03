using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetriaController : ControllerBase
{
    private readonly AppDbContext _context;

    public TelemetriaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RegistroTelemetria>>> GetAll()
    {
        return await _context.RegistrosTelemetria.Include(r => r.Bateria).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RegistroTelemetria>> GetById(int id)
    {
        var registro = await _context.RegistrosTelemetria.Include(r => r.Bateria).FirstOrDefaultAsync(r => r.Id == id);
        if (registro == null) return NotFound();
        return registro;
    }

    // POST: Monitoramento de Segurança
    [HttpPost]
    public async Task<ActionResult<RegistroTelemetria>> Create(RegistroTelemetria registro)
    {
        var bateria = await _context.Baterias.FindAsync(registro.BateriaId);
        if (bateria == null)
            return NotFound($"Bateria com Id {registro.BateriaId} não encontrada.");

        if (registro.Temperatura > 85)
        {
            Console.WriteLine($"⚠ ALERTA DE SEGURANÇA: Risco térmico detectado na bateria {bateria.NumeroSerie}! Registro bloqueado para investigação.");
            return BadRequest($"⚠ ALERTA DE SEGURANÇA: Risco térmico detectado na bateria {bateria.NumeroSerie}! Registro bloqueado para investigação.");
        }

        registro.DataLeitura = DateTime.UtcNow;
        _context.RegistrosTelemetria.Add(registro);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = registro.Id }, registro);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var registro = await _context.RegistrosTelemetria.FindAsync(id);
        if (registro == null) return NotFound();
        _context.RegistrosTelemetria.Remove(registro);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
