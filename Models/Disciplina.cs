namespace ContasAcademicas.Models;

public class Disciplina
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal CustoEmCreditos { get; set; }
}
