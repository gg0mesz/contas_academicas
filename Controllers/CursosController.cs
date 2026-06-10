using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;
using ContasAcademicas.DTOs;
using ContasAcademicas.Models;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CursosController : ControllerBase
{
    private readonly AppDbContext _context;

    public CursosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Cursos
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cursos = await _context.Cursos.ToListAsync();
        return Ok(cursos);
    }

    // GET: api/Cursos/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso is null)
            return NotFound(new { mensagem = "Curso não encontrado." });
        return Ok(curso);
    }

    // POST: api/Cursos
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarCursoRequest request)
    {
        var curso = new Curso
        {
            Nome = request.Nome,
            CargaHorariaTotal = request.CargaHorariaTotal,
            Coordenador = request.Coordenador
        };

        _context.Cursos.Add(curso);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = curso.Id }, curso);
    }

    // PUT: api/Cursos/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarCursoRequest request)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso is null)
            return NotFound(new { mensagem = "Curso não encontrado." });

        curso.Nome = request.Nome;
        curso.CargaHorariaTotal = request.CargaHorariaTotal;
        curso.Coordenador = request.Coordenador;

        await _context.SaveChangesAsync();
        return Ok(curso);
    }

    // DELETE: api/Cursos/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso is null)
            return NotFound(new { mensagem = "Curso não encontrado." });

        _context.Cursos.Remove(curso);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
