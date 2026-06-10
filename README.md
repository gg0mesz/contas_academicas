# Contas Acadêmicas API

Sistema de gestão de créditos acadêmicos desenvolvido para a **Universidade Tiradentes (UNIT)** como parte da disciplina de desenvolvimento web. A ideia é simples: cada aluno tem uma conta com saldo em créditos, e esse saldo só pode mudar pelos métodos da própria entidade — sem atalhos.

---

## Começando

Você vai precisar só do [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Não precisa instalar banco de dados, configurar nada, criar tabelas. É só rodar:

```bash
dotnet restore
dotnet run
```

O SQLite cria o arquivo `contasacademicas.db` sozinho na primeira execução. O Swagger abre na raiz `http://localhost:5000` — é por lá que você testa tudo.

---

## O que esse sistema faz

O coração do projeto é a `ContaAcademica`. Ela guarda matrícula, nome e curso do aluno, mas o saldo de créditos é privado — não tem como alguém de fora setar o valor diretamente. A única forma de mudar o saldo é pelos métodos `AdicionarCreditos` e `ConsumirCreditos`, que validam as regras de negócio antes de qualquer coisa.

Além da conta principal, o sistema gerencia:

- **Alunos** — dados cadastrais separados da lógica financeira
- **Cursos** — catálogo de cursos da instituição
- **Disciplinas** — matérias com custo em créditos para matrícula
- **Histórico de Transações** — cada débito ou crédito fica registrado com data e hora
- **Carteirinha Digital** — vínculo do aluno com os serviços do campus
- **Matrícula em Disciplinas** — quando o aluno usa créditos para entrar em uma matéria

---

## Os 6 cenários de teste

Esses são os fluxos obrigatórios para validação da atividade. Rode na ordem para ver o saldo evoluindo:

| # | O que testar | Endpoint | Esperado |
|---|---|---|---|
| 1 | Criar conta | `POST /api/ContasAcademicas` | `201` — saldo nasce zerado |
| 2 | Adicionar 50 créditos | `PUT /{matricula}/creditar` com `{"valor": 50}` | `200` — saldo = 50,00 |
| 3 | Tentar crédito negativo | `PUT /{matricula}/creditar` com `{"valor": -10}` | `400` — erro, saldo intacto |
| 4 | Consumir 20 créditos | `PUT /{matricula}/consumir` com `{"valor": 20}` | `200` — saldo = 30,00 |
| 5 | Tentar consumir mais do que tem | `PUT /{matricula}/consumir` com `{"valor": 200}` | `400` — "Saldo insuficiente." |
| 6 | Buscar matrícula que não existe | `GET /api/ContasAcademicas/INEXISTENTE` | `404` — "Conta não encontrada." |

---

## Estrutura de pastas

```
ContasAcademicas/
├── Controllers/          ← Um controller por entidade
│   ├── ContasAcademicasController.cs
│   ├── AlunosController.cs
│   ├── CursosController.cs
│   ├── DisciplinasController.cs
│   ├── MatriculasDisciplinasController.cs
│   ├── CarteirinhasDigitaisController.cs
│   └── HistoricoTransacoesController.cs
├── Data/
│   └── AppDbContext.cs   ← Configuração do EF Core
├── DTOs/
│   └── Dtos.cs           ← Contratos de entrada e saída
├── Models/               ← Entidades do domínio
│   ├── ContaAcademica.cs ← A entidade principal, com encapsulamento
│   └── ...
├── wwwroot/
│   └── index.html        ← Página de apresentação da API
├── Program.cs
└── appsettings.json
```

---

## Decisões técnicas

**Por que `private set` em vez de backing field?**
O EF Core 8 reconhece propriedades com `private set` sem nenhuma configuração extra no `OnModelCreating`. Tentei mapear via backing field (`_saldoCreditos`) mas o SQLite entrava em loop na inicialização — `private set` resolve com menos código e sem gambiarras.

**Por que SQLite?**
Zero configuração. Em produção ou para uma entrega mais robusta, trocar para SQL Server é mudar duas linhas no `Program.cs` e instalar um pacote NuGet.

**Por que o histórico é gerado automaticamente?**
Toda chamada a `/creditar` ou `/consumir` que tem sucesso já grava um registro em `HistoricoTransacoes`. Quem usa a API não precisa se preocupar com isso — o rastreamento acontece por baixo dos panos.

---

## Trocar para SQL Server (opcional)

Se quiser usar SQL Server no lugar do SQLite:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

Em `Program.cs`, troque:
```csharp
options.UseSqlite(...)
```
por:
```csharp
options.UseSqlServer("sua-connection-string-aqui")
```
