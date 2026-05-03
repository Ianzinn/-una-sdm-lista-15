using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/intelligence")]
public class GridIntelligenceController : ControllerBase
{
    private readonly AppDbContext _context;

    public GridIntelligenceController(AppDbContext context)
    {
        _context = context;
    }

    // Agregação Distribuída: CustoProcessamento total por cidade
    [HttpGet("carbon-footprint")]
    public async Task<IActionResult> GetCarbonFootprint()
    {
        // Simulação de latência de rede (sensor IoT via MQTT/HTTP lento)
        await Task.Delay(3000);

        var resultado = await _context.OrdensReciclagem
            .Include(o => o.EstacaoCarga)
            .GroupBy(o => o.EstacaoCarga!.Localizacao)
            .Select(g => new
            {
                Cidade = g.Key,
                CustoTotalProcessamento = g.Sum(o => o.CustoProcessamento),
                TotalOrdens = g.Count()
            })
            .ToListAsync();

        return Ok(resultado);
    }
}
