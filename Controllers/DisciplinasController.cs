using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;
using ContasAcademicas.DTOs;
using ContasAcademicas.Models;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplinasController : ControllerBase
{
    private readonly AppDbContext _context;

    public DisciplinasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Disciplinas
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var disciplinas = await _context.Disciplinas.ToListAsync();
        return Ok(disciplinas);
    }

    // GET: api/Disciplinas/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var disciplina = await _context.Disciplinas.FindAsync(id);
        if (disciplina is null)
            return NotFound(new { mensagem = "Disciplina não encontrada." });
        return Ok(disciplina);
    }

    // POST: api/Disciplinas
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarDisciplinaRequest request)
    {
        var disciplina = new Disciplina
        {
            Nome = request.Nome,
            CustoEmCreditos = request.CustoEmCreditos
        };

        _context.Disciplinas.Add(disciplina);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = disciplina.Id }, disciplina);
    }

    // PUT: api/Disciplinas/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarDisciplinaRequest request)
    {
        var disciplina = await _context.Disciplinas.FindAsync(id);
        if (disciplina is null)
            return NotFound(new { mensagem = "Disciplina não encontrada." });

        disciplina.Nome = request.Nome;
        disciplina.CustoEmCreditos = request.CustoEmCreditos;

        await _context.SaveChangesAsync();
        return Ok(disciplina);
    }

    // DELETE: api/Disciplinas/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var disciplina = await _context.Disciplinas.FindAsync(id);
        if (disciplina is null)
            return NotFound(new { mensagem = "Disciplina não encontrada." });

        _context.Disciplinas.Remove(disciplina);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
