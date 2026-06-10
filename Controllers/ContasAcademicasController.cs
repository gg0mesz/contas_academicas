using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;
using ContasAcademicas.DTOs;
using ContasAcademicas.Models;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContasAcademicasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ContasAcademicasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/ContasAcademicas
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contas = await _context.ContasAcademicas.ToListAsync();
        var response = contas.Select(c => new ContaResponse(c.Matricula, c.NomeAluno, c.Curso, c.SaldoCreditos));
        return Ok(response);
    }

    // GET: api/ContasAcademicas/{matricula}
    // Cenário 6: Conta inexistente → 404
    [HttpGet("{matricula}")]
    public async Task<IActionResult> GetByMatricula(string matricula)
    {
        var conta = await _context.ContasAcademicas.FindAsync(matricula);
        if (conta is null)
            return NotFound(new { mensagem = "Conta não encontrada." });

        return Ok(new ContaResponse(conta.Matricula, conta.NomeAluno, conta.Curso, conta.SaldoCreditos));
    }

    // POST: api/ContasAcademicas
    // Cenário 1: Criar conta válida → 201, saldo = 0
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarContaRequest request)
    {
        if (await _context.ContasAcademicas.AnyAsync(c => c.Matricula == request.Matricula))
            return Conflict(new { mensagem = "Já existe uma conta com esta matrícula." });

        var conta = new ContaAcademica(request.Matricula, request.NomeAluno, request.Curso);
        _context.ContasAcademicas.Add(conta);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByMatricula), new { matricula = conta.Matricula },
            new ContaResponse(conta.Matricula, conta.NomeAluno, conta.Curso, conta.SaldoCreditos));
    }

    // PUT: api/ContasAcademicas/{matricula}/creditar
    // Cenário 2: Crédito válido (+50) → saldo = 50
    // Cenário 3: Crédito negativo (-10) → 400
    [HttpPut("{matricula}/creditar")]
    public async Task<IActionResult> Creditar(string matricula, [FromBody] CreditarRequest request)
    {
        var conta = await _context.ContasAcademicas.FindAsync(matricula);
        if (conta is null)
            return NotFound(new { mensagem = "Conta não encontrada." });

        try
        {
            conta.AdicionarCreditos(request.Valor);
            await _context.SaveChangesAsync();

            // Registrar histórico
            _context.HistoricoTransacoes.Add(new HistoricoTransacao
            {
                Matricula = matricula,
                TipoOperacao = "Credito",
                Valor = request.Valor,
                DataHoraOperacao = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensagem = $"Crédito adicionado com sucesso.",
                saldoAtual = conta.SaldoCreditos
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // PUT: api/ContasAcademicas/{matricula}/consumir
    // Cenário 4: Consumo válido (20 com saldo 50) → saldo = 30
    // Cenário 5: Consumo > saldo (200 com saldo 50) → 400
    [HttpPut("{matricula}/consumir")]
    public async Task<IActionResult> Consumir(string matricula, [FromBody] ConsumirRequest request)
    {
        var conta = await _context.ContasAcademicas.FindAsync(matricula);
        if (conta is null)
            return NotFound(new { mensagem = "Conta não encontrada." });

        try
        {
            conta.ConsumirCreditos(request.Valor);
            await _context.SaveChangesAsync();

            // Registrar histórico
            _context.HistoricoTransacoes.Add(new HistoricoTransacao
            {
                Matricula = matricula,
                TipoOperacao = "Consumo",
                Valor = request.Valor,
                DataHoraOperacao = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensagem = $"Créditos consumidos com sucesso.",
                saldoAtual = conta.SaldoCreditos
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // DELETE: api/ContasAcademicas/{matricula}
    [HttpDelete("{matricula}")]
    public async Task<IActionResult> Deletar(string matricula)
    {
        var conta = await _context.ContasAcademicas.FindAsync(matricula);
        if (conta is null)
            return NotFound(new { mensagem = "Conta não encontrada." });

        _context.ContasAcademicas.Remove(conta);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
