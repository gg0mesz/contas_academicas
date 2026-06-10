namespace ContasAcademicas.Models;

public class MatriculaDisciplina
{
    public int Id { get; set; }
    public string MatriculaAluno { get; set; } = string.Empty;
    public int DisciplinaId { get; set; }
    public string Status { get; set; } = "Ativo"; // "Ativo", "Aprovado", "Reprovado"
}
