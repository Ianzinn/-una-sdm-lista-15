using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstacoesCargaController : ControllerBase
{
    private readonly AppDbContext _context;

    public EstacoesCargaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstacaoCarga>>> GetAll()
    {
        return await _context.EstacoesCarga.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EstacaoCarga>> GetById(int id)
    {
        var estacao = await _context.EstacoesCarga.FindAsync(id);
        if (estacao == null) return NotFound();
        return estacao;
    }

    [HttpPost]
    public async Task<ActionResult<EstacaoCarga>> Create(EstacaoCarga estacao)
    {
        _context.EstacoesCarga.Add(estacao);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = estacao.Id }, estacao);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, EstacaoCarga estacao)
    {
        if (id != estacao.Id) return BadRequest();
        _context.Entry(estacao).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var estacao = await _context.EstacoesCarga.FindAsync(id);
        if (estacao == null) return NotFound();
        _context.EstacoesCarga.Remove(estacao);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
