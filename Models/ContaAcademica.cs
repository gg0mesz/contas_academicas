namespace ContasAcademicas.Models;

public class ContaAcademica
{
    public string Matricula { get; set; } = string.Empty;
    public string NomeAluno { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
    public decimal SaldoCreditos { get; private set; } = 0;

    // Construtor privado exigido pelo EF Core
    private ContaAcademica() { }

    public ContaAcademica(string matricula, string nomeAluno, string curso)
    {
        Matricula = matricula;
        NomeAluno = nomeAluno;
        Curso = curso;
        SaldoCreditos = 0;
    }

    public void AdicionarCreditos(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor para adicionar créditos deve ser maior que zero.");
        SaldoCreditos += valor;
    }

    public void ConsumirCreditos(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor para consumir créditos deve ser maior que zero.");
        if (valor > SaldoCreditos)
            throw new InvalidOperationException("Saldo insuficiente.");
        SaldoCreditos -= valor;
    }
}
