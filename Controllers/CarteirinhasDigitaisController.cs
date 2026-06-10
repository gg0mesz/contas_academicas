using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Data;
using ContasAcademicas.DTOs;
using ContasAcademicas.Models;

namespace ContasAcademicas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarteirinhasDigitaisController : ControllerBase
{
    private readonly AppDbContext _context;

    public CarteirinhasDigitaisController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/CarteirinhasDigitais
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var carteirinhas = await _context.CarteirinhasDigitais.ToListAsync();
        return Ok(carteirinhas);
    }

    // GET: api/CarteirinhasDigitais/{numeroCartao}
    [HttpGet("{numeroCartao}")]
    public async Task<IActionResult> GetById(string numeroCartao)
    {
        var carteirinha = await _context.CarteirinhasDigitais.FindAsync(numeroCartao);
        if (carteirinha is null)
            return NotFound(new { mensagem = "Carteirinha não encontrada." });
        return Ok(carteirinha);
    }

    // POST: api/CarteirinhasDigitais
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarCarteirinhaRequest request)
    {
        if (await _context.CarteirinhasDigitais.AnyAsync(c => c.NumeroCartao == request.NumeroCartao))
            return Conflict(new { mensagem = "Já existe uma carteirinha com este número." });

        var carteirinha = new CarteirinhaDigital
        {
            NumeroCartao = request.NumeroCartao,
            MatriculaAluno = request.MatriculaAluno,
            StatusAtivo = true,
            DataValidade = request.DataValidade
        };

        _context.CarteirinhasDigitais.Add(carteirinha);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { numeroCartao = carteirinha.NumeroCartao }, carteirinha);
    }

    // PUT: api/CarteirinhasDigitais/{numeroCartao}
    [HttpPut("{numeroCartao}")]
    public async Task<IActionResult> Atualizar(string numeroCartao, [FromBody] AtualizarCarteirinhaRequest request)
    {
        var carteirinha = await _context.CarteirinhasDigitais.FindAsync(numeroCartao);
        if (carteirinha is null)
            return NotFound(new { mensagem = "Carteirinha não encontrada." });

        carteirinha.StatusAtivo = request.StatusAtivo;
        carteirinha.DataValidade = request.DataValidade;

        await _context.SaveChangesAsync();
        return Ok(carteirinha);
    }

    // DELETE: api/CarteirinhasDigitais/{numeroCartao}
    [HttpDelete("{numeroCartao}")]
    public async Task<IActionResult> Deletar(string numeroCartao)
    {
        var carteirinha = await _context.CarteirinhasDigitais.FindAsync(numeroCartao);
        if (carteirinha is null)
            return NotFound(new { mensagem = "Carteirinha não encontrada." });

        _context.CarteirinhasDigitais.Remove(carteirinha);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
