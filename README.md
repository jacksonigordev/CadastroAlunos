# 📚 CadastroAluno — Sistema de Cadastro de Professores e Turmas

> Aplicação console desenvolvida em **C# com .NET 9**, aplicando os princípios de **Programação Orientada a Objetos (POO)** e persistência de dados com **Entity Framework Core + SQL Server**.

---

## 📋 Sobre o Projeto

Este projeto foi desenvolvido como um desafio proposto por um amigo (Matheus Peluso), com o objetivo de praticar POO em C# de forma aplicada. O sistema permite:

- ✅ Cadastrar **Professores** (nome e matéria)
- 🔍 Buscar todos os **Professores** cadastrados (com seus IDs)
- ✅ Cadastrar **Turmas** vinculadas a um **Professor** existente via chave estrangeira
- 🔍 Buscar todas as **Turmas** com as informações do **Professor** associado (via `INCLUDE`)
- 🗑️ **Deletar** Turmas ou Professores pelo ID

---

## 🚀 Tecnologias Utilizadas

| Tecnologia | Versão | Finalidade |
|---|---|---|
| [C#](https://learn.microsoft.com/pt-br/dotnet/csharp/) | .NET 9 | Linguagem principal |
| [.NET](https://dotnet.microsoft.com/) | 9.0 | Plataforma de execução |
| [Entity Framework Core](https://learn.microsoft.com/pt-br/ef/core/) | 9.0.0 | ORM para mapeamento objeto-relacional |
| [EF Core SQL Server](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer) | 9.0.0 | Provedor do banco de dados |
| [EF Core Tools](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.Tools) | 9.0.0 | Migrations via CLI |
| [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations) | 5.0.0 | Validações de entidades |
| [SQL Server](https://www.microsoft.com/pt-br/sql-server) | — | Banco de dados relacional |

---

## 🏗️ Arquitetura do Projeto

O projeto segue uma arquitetura em camadas inspirada em padrões MVC e Repository Pattern:

```
CadastroAluno/
 ├── Entities/               # Entidades do domínio (modelos)
 │    ├── Professor.cs       # Entidade Professor
 │    └── Turma.cs           # Entidade Turma (FK para Professor)
 │
 ├── Contexts/               # Contexto do Entity Framework
 │    └── DataContext.cs     # Configuração do DbContext e DbSets
 │
 ├── Repositories/           # Camada de acesso a dados
 │    ├── ProfessorRepository.cs
 │    └── TurmaRepository.cs
 │
 ├── Controllers/            # Lógica de controle e interação com usuário
 │    └── CadastroController.cs
 │
 ├── Maping/                 # Configurações Fluent API do EF Core
 │
 ├── Migrations/             # Migrações geradas pelo EF Core
 │
 └── Program.cs              # Ponto de entrada — menu interativo console
```

---

## 🗄️ Modelo de Dados

```csharp
// Entidade Professor — 1 professor pode ter N turmas
public class Professor
{
    public Guid IdProfessor { get; set; }
    public string? NomeProfessor { get; set; }
    public string? MateriaProfessor { get; set; }
    public ICollection<Turma>? Turmas { get; set; }
}

// Entidade Turma — N:1 com Professor
public class Turma
{
    public Guid IdTurma { get; set; }
    public string NomeTurma { get; set; }
    public string MateriaTurma { get; set; }
    public string DescricaoTurma { get; set; }
    public Guid IdProfessorFk { get; set; }   // Chave estrangeira
    public Professor? Professor { get; set; }  // Navigation property
}
```

**Relacionamento:** `Professor` → `Turma` — **Um para Muitos (1:N)**

---

## ⚙️ Como Executar

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/pt-br/sql-server/sql-server-downloads) (local ou remoto)
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)

### Passos

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/jacksonigordev/CadastroAlunos.git
   cd CadastroAlunos
   ```

2. **Configure a connection string** em `Contexts/DataContext.cs` com os dados do seu SQL Server.

3. **Aplique as migrations** para criar o banco:
   ```bash
   dotnet ef database update
   ```

4. **Execute o projeto:**
   ```bash
   dotnet run
   ```

---

## 🖥️ Menu Interativo

```
***** CADASTRO DE MATÉRIAS E PROFESSORES PARA ALUNOS *****

Digite 1 para cadastrar Professor.
Digite 2 para buscar ID Professores.
Digite 3 para cadastrar Turma.
Digite 4 para buscar Turmas.
Digite 5 para Deletar Turmas ou Professores.
```

---

## 🧠 Conceitos Aplicados

- **POO (Programação Orientada a Objetos):** Encapsulamento, abstração e separação de responsabilidades
- **Repository Pattern:** Desacopla a lógica de acesso a dados da lógica de negócio
- **Entity Framework Core Migrations:** Versionamento automático do schema do banco
- **Navigation Properties & Include:** Carregamento de entidades relacionadas (eager loading)
- **GUID como chave primária:** Identificadores únicos universais para evitar colisões

---

## 📦 Pacotes NuGet

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
<PackageReference Include="System.ComponentModel.Annotations" Version="5.0.0" />
```

---

## 👨‍💻 Autor

Desenvolvido por **Jackson Igor**

[![GitHub](https://img.shields.io/badge/GitHub-jacksonigordev-181717?style=for-the-badge&logo=github)](https://github.com/jacksonigordev)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Jackson%20Igor-0A66C2?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/jacksonigordev)
[![WhatsApp](https://img.shields.io/badge/WhatsApp-(67)%2099290--4453-25D366?style=for-the-badge&logo=whatsapp)](https://wa.me/5567992904453)

---

> 💡 *"A melhor forma de aprender é colocando em prática."*
