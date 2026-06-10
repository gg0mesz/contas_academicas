namespace ContasAcademicas.DTOs;

// ===== ContaAcademica DTOs =====
public record CriarContaRequest(string Matricula, string NomeAluno, string Curso);
public record CreditarRequest(decimal Valor);
public record ConsumirRequest(decimal Valor);

public record ContaResponse(string Matricula, string NomeAluno, string Curso, decimal SaldoCreditos);

// ===== Aluno DTOs =====
public record CriarAlunoRequest(
    string Matricula,
    string NomeCompleto,
    string EmailInstitucional,
    DateTime DataNascimento);

public record AtualizarAlunoRequest(
    string NomeCompleto,
    string EmailInstitucional,
    DateTime DataNascimento);

// ===== Curso DTOs =====
public record CriarCursoRequest(string Nome, int CargaHorariaTotal, string Coordenador);
public record AtualizarCursoRequest(string Nome, int CargaHorariaTotal, string Coordenador);

// ===== Disciplina DTOs =====
public record CriarDisciplinaRequest(string Nome, decimal CustoEmCreditos);
public record AtualizarDisciplinaRequest(string Nome, decimal CustoEmCreditos);

// ===== MatriculaDisciplina DTOs =====
public record CriarMatriculaDisciplinaRequest(string MatriculaAluno, int DisciplinaId);
public record AtualizarMatriculaDisciplinaRequest(string Status);

// ===== CarteirinhaDigital DTOs =====
public record CriarCarteirinhaRequest(
    string NumeroCartao,
    string MatriculaAluno,
    DateTime DataValidade);

public record AtualizarCarteirinhaRequest(bool StatusAtivo, DateTime DataValidade);
