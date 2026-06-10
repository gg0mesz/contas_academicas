namespace ContasAcademicas.Models;

public class Curso
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int CargaHorariaTotal { get; set; }
    public string Coordenador { get; set; } = string.Empty;
}
