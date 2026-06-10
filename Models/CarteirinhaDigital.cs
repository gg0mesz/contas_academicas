namespace ContasAcademicas.Models;

public class CarteirinhaDigital
{
    public string NumeroCartao { get; set; } = string.Empty;
    public string MatriculaAluno { get; set; } = string.Empty;
    public bool StatusAtivo { get; set; }
    public DateTime DataValidade { get; set; }
}
