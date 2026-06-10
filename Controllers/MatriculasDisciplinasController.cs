using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;
using ContasAcademicas.DTOs;
using ContasAcademicas.Models;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatriculasDisciplinasController : ControllerBase
{
    private readonly AppDbContext _context;

    public MatriculasDisciplinasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/MatriculasDisciplinas
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var matriculas = await _context.MatriculasDisciplinas.ToListAsync();
        return Ok(matriculas);
    }

    // GET: api/MatriculasDisciplinas/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var matricula = await _context.MatriculasDisciplinas.FindAsync(id);
        if (matricula is null)
            return NotFound(new { mensagem = "Matrícula em disciplina não encontrada." });
        return Ok(matricula);
    }

    // POST: api/MatriculasDisciplinas
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarMatriculaDisciplinaRequest request)
    {
        var disciplina = await _context.Disciplinas.FindAsync(request.DisciplinaId);
        if (disciplina is null)
            return NotFound(new { mensagem = "Disciplina não encontrada." });

        var conta = await _context.ContasAcademicas.FindAsync(request.MatriculaAluno);
        if (conta is null)
            return NotFound(new { mensagem = "Conta acadêmica não encontrada." });

        try
        {
            conta.ConsumirCreditos(disciplina.CustoEmCreditos);
            await _context.SaveChangesAsync();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }

        var matriculaDisciplina = new MatriculaDisciplina
        {
            MatriculaAluno = request.MatriculaAluno,
            DisciplinaId = request.DisciplinaId,
            Status = "Ativo"
        };

        _context.MatriculasDisciplinas.Add(matriculaDisciplina);

        _context.HistoricoTransacoes.Add(new HistoricoTransacao
        {
            Matricula = request.MatriculaAluno,
            TipoOperacao = "Consumo",
            Valor = disciplina.CustoEmCreditos,
            DataHoraOperacao = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = matriculaDisciplina.Id }, matriculaDisciplina);
    }

    // PUT: api/MatriculasDisciplinas/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarMatriculaDisciplinaRequest request)
    {
        var matricula = await _context.MatriculasDisciplinas.FindAsync(id);
        if (matricula is null)
            return NotFound(new { mensagem = "Matrícula em disciplina não encontrada." });

        matricula.Status = request.Status;
        await _context.SaveChangesAsync();
        return Ok(matricula);
    }

    // DELETE: api/MatriculasDisciplinas/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var matricula = await _context.MatriculasDisciplinas.FindAsync(id);
        if (matricula is null)
            return NotFound(new { mensagem = "Matrícula em disciplina não encontrada." });

        _context.MatriculasDisciplinas.Remove(matricula);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
