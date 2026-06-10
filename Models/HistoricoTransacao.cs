namespace ContasAcademicas.Models;

public class HistoricoTransacao
{
    public int Id { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string TipoOperacao { get; set; } = string.Empty; // "Credito" ou "Consumo"
    public decimal Valor { get; set; }
    public DateTime DataHoraOperacao { get; set; }
}
