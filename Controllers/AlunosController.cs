using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;
using ContasAcademicas.DTOs;
using ContasAcademicas.Models;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlunosController : ControllerBase
{
    private readonly AppDbContext _context;

    public AlunosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Alunos
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var alunos = await _context.Alunos.ToListAsync();
        return Ok(alunos);
    }

    // GET: api/Alunos/{matricula}
    [HttpGet("{matricula}")]
    public async Task<IActionResult> GetByMatricula(string matricula)
    {
        var aluno = await _context.Alunos.FindAsync(matricula);
        if (aluno is null)
            return NotFound(new { mensagem = "Aluno não encontrado." });
        return Ok(aluno);
    }

    // POST: api/Alunos
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarAlunoRequest request)
    {
        if (await _context.Alunos.AnyAsync(a => a.Matricula == request.Matricula))
            return Conflict(new { mensagem = "Já existe um aluno com esta matrícula." });

        var aluno = new Aluno
        {
            Matricula = request.Matricula,
            NomeCompleto = request.NomeCompleto,
            EmailInstitucional = request.EmailInstitucional,
            DataNascimento = request.DataNascimento
        };

        _context.Alunos.Add(aluno);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByMatricula), new { matricula = aluno.Matricula }, aluno);
    }

    // PUT: api/Alunos/{matricula}
    [HttpPut("{matricula}")]
    public async Task<IActionResult> Atualizar(string matricula, [FromBody] AtualizarAlunoRequest request)
    {
        var aluno = await _context.Alunos.FindAsync(matricula);
        if (aluno is null)
            return NotFound(new { mensagem = "Aluno não encontrado." });

        aluno.NomeCompleto = request.NomeCompleto;
        aluno.EmailInstitucional = request.EmailInstitucional;
        aluno.DataNascimento = request.DataNascimento;

        await _context.SaveChangesAsync();
        return Ok(aluno);
    }

    // DELETE: api/Alunos/{matricula}
    [HttpDelete("{matricula}")]
    public async Task<IActionResult> Deletar(string matricula)
    {
        var aluno = await _context.Alunos.FindAsync(matricula);
        if (aluno is null)
            return NotFound(new { mensagem = "Aluno não encontrado." });

        _context.Alunos.Remove(aluno);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
