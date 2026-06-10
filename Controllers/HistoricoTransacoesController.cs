using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HistoricoTransacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public HistoricoTransacoesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/HistoricoTransacoes
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var historico = await _context.HistoricoTransacoes
            .OrderByDescending(h => h.DataHoraOperacao)
            .ToListAsync();
        return Ok(historico);
    }

    // GET: api/HistoricoTransacoes/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var transacao = await _context.HistoricoTransacoes.FindAsync(id);
        if (transacao is null)
            return NotFound(new { mensagem = "Transação não encontrada." });
        return Ok(transacao);
    }

    // GET: api/HistoricoTransacoes/matricula/{matricula}
    [HttpGet("matricula/{matricula}")]
    public async Task<IActionResult> GetByMatricula(string matricula)
    {
        var historico = await _context.HistoricoTransacoes
            .Where(h => h.Matricula == matricula)
            .OrderByDescending(h => h.DataHoraOperacao)
            .ToListAsync();
        return Ok(historico);
    }

    // DELETE: api/HistoricoTransacoes/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var transacao = await _context.HistoricoTransacoes.FindAsync(id);
        if (transacao is null)
            return NotFound(new { mensagem = "Transação não encontrada." });

        _context.HistoricoTransacoes.Remove(transacao);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
