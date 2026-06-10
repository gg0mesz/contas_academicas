using Microsoft.EntityFrameworkCore;
using ContasAcademicas.Models;

namespace ContasAcademicas.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ContaAcademica> ContasAcademicas { get; set; }
    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<HistoricoTransacao> HistoricoTransacoes { get; set; }
    public DbSet<Disciplina> Disciplinas { get; set; }
    public DbSet<MatriculaDisciplina> MatriculasDisciplinas { get; set; }
    public DbSet<CarteirinhaDigital> CarteirinhasDigitais { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ContaAcademica
        modelBuilder.Entity<ContaAcademica>(entity =>
        {
            entity.HasKey(e => e.Matricula);
            entity.Property(e => e.Matricula).HasMaxLength(20).IsRequired();
            entity.Property(e => e.NomeAluno).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Curso).HasMaxLength(100).IsRequired();
            // EF Core 8 suporta private set nativamente — sem backing field manual
            entity.Property(e => e.SaldoCreditos).HasColumnType("decimal(18,2)");
        });

        // Aluno
        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.HasKey(e => e.Matricula);
            entity.Property(e => e.Matricula).HasMaxLength(20).IsRequired();
            entity.Property(e => e.NomeCompleto).HasMaxLength(150).IsRequired();
            entity.Property(e => e.EmailInstitucional).HasMaxLength(150).IsRequired();
        });

        // Curso
        modelBuilder.Entity<Curso>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Coordenador).HasMaxLength(150);
        });

        // HistoricoTransacao
        modelBuilder.Entity<HistoricoTransacao>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Matricula).HasMaxLength(20).IsRequired();
            entity.Property(e => e.TipoOperacao).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Valor).HasColumnType("decimal(18,2)");
        });

        // Disciplina
        modelBuilder.Entity<Disciplina>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).HasMaxLength(150).IsRequired();
            entity.Property(e => e.CustoEmCreditos).HasColumnType("decimal(18,2)");
        });

        // MatriculaDisciplina
        modelBuilder.Entity<MatriculaDisciplina>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MatriculaAluno).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        });

        // CarteirinhaDigital
        modelBuilder.Entity<CarteirinhaDigital>(entity =>
        {
            entity.HasKey(e => e.NumeroCartao);
            entity.Property(e => e.NumeroCartao).HasMaxLength(50).IsRequired();
            entity.Property(e => e.MatriculaAluno).HasMaxLength(20).IsRequired();
        });
    }
}
