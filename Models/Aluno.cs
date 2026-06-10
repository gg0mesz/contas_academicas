namespace ContasAcademicas.Models;

public class Aluno
{
    public string Matricula { get; set; } = string.Empty;
    public string NomeCompleto { get; set; } = string.Empty;
    public string EmailInstitucional { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
}
