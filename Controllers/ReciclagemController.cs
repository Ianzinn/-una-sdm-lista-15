using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReciclagemController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReciclagemController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdemReciclagem>>> GetAll()
    {
        return await _context.OrdensReciclagem
            .Include(o => o.Bateria)
            .Include(o => o.EstacaoCarga)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdemReciclagem>> GetById(int id)
    {
        var ordem = await _context.OrdensReciclagem
            .Include(o => o.Bateria)
            .Include(o => o.EstacaoCarga)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (ordem == null) return NotFound();
        return ordem;
    }

    // POST: Solicitação de Reciclagem (Lógica de Sustentabilidade)
    [HttpPost]
    public async Task<ActionResult<OrdemReciclagem>> Create(OrdemReciclagem ordem)
    {
        var bateria = await _context.Baterias.FindAsync(ordem.BateriaId);
        if (bateria == null)
            return NotFound($"Bateria com Id {ordem.BateriaId} não encontrada.");

        var estacao = await _context.EstacoesCarga.FindAsync(ordem.EstacaoId);
        if (estacao == null)
            return NotFound($"Estação de carga com Id {ordem.EstacaoId} não encontrada.");

        // Validação de Eficiência: SoH > 60% → encaminhar para Second Life
        if (bateria.SaudeBateria > 60)
            return BadRequest("Bateria com saúde superior a 60%. Encaminhe para o programa de Reuso Doméstico (Second Life) em vez de reciclagem.");

        // Custo de Carbono: taxa ambiental para estações Ultra-Rapida
        if (estacao.TipoCarga == "Ultra-Rapida")
            ordem.CustoProcessamento += 250.00m;

        _context.OrdensReciclagem.Add(ordem);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = ordem.Id }, ordem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ordem = await _context.OrdensReciclagem.FindAsync(id);
        if (ordem == null) return NotFound();
        _context.OrdensReciclagem.Remove(ordem);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
