using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BateriasController : ControllerBase
{
    private readonly AppDbContext _context;

    public BateriasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bateria>>> GetAll()
    {
        return await _context.Baterias.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bateria>> GetById(int id)
    {
        var bateria = await _context.Baterias.FindAsync(id);
        if (bateria == null) return NotFound();
        return bateria;
    }

    [HttpPost]
    public async Task<ActionResult<Bateria>> Create(Bateria bateria)
    {
        _context.Baterias.Add(bateria);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = bateria.Id }, bateria);
    }

    [HttpPatch("{id}/saude")]
    public async Task<IActionResult> AtualizarSaude(int id, [FromBody] int novaSaude)
    {
        var bateria = await _context.Baterias.FindAsync(id);
        if (bateria == null) return NotFound();

        if (bateria.SaudeBateria < 10 && novaSaude > bateria.SaudeBateria)
            return Conflict("Bateria inativa (SoH < 10%). Tentativa de atualização de saúde bloqueada por suspeita de fraude de dados.");

        bateria.SaudeBateria = novaSaude;
        await _context.SaveChangesAsync();
        return Ok(bateria);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var bateria = await _context.Baterias.FindAsync(id);
        if (bateria == null) return NotFound();
        _context.Baterias.Remove(bateria);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
