/*
 
DESAFIO DADO POR UM AMIGO - MATHEUS PELUSO.

ENTIDADE PROFESSOR
ENTIDADE ALUNO

CADASTRAR PROFESSORES
CADASTRAR ALUNOS > DENTRO DO CADASTRO DE ALUNOS > BUSCAR O "ID" DO PROFESSOR JÁ CADASTRADO (OBS - INCLUDE PROFESSOR)

CadastroAluno
 ├── Entities
 │    ├── Professor.cs
 │    └── Turma.cs
 │
 ├── Contexts
 │    └── DataContext.cs
 │
 ├── Repositories
 │      └── ProfessorRepository.cs
 │         └── TurmaRepository.csy.cs
 │
 ├── Controllers
 │    ├── ProfessorController.cs
 │    └── TurmaController.cs
 │
 └── Program.cs

 */


using CadastroAluno.Controllers;

var cadastroControler = new CadastroController();
var opcao = true;

while(opcao)
{
    Console.WriteLine("\n***** cadastro de matérias e professores para alunos *****".ToUpper());

    Console.WriteLine("\nDigite 1 para cadastrar Professor.");
    Console.WriteLine("Digite 2 para buscar ID Professores.");
    Console.WriteLine("Digite 3 para cadastrar Turma.");
    Console.WriteLine("Digite 4 para buscar Turmas");
    Console.WriteLine("Digite 5 para Deletar Turmas ou Professores.");

    var opcaoSwitch = Console.ReadLine();

    switch (opcaoSwitch)
    {

        case "1":
            cadastroControler.CadastrarProfessor();
            Console.WriteLine("\nAperte qualquer tecla para voltar ao menu princípal.");
            Console.ReadKey();
            Console.Clear();
            break;
        case "2":
            cadastroControler.BuscarProfessor();
            Console.WriteLine("\nAperte qualquer tecla para voltar ao menu princípal.");
            Console.ReadKey();
            Console.Clear();
            break;
        case "3":
            cadastroControler.CadastrarTurma();
            Console.WriteLine("\nAperte qualquer tecla para voltar ao menu princípal.");
            Console.ReadKey();
            Console.Clear();
            break;
        case "4":
            cadastroControler.BuscarTurma();
            Console.WriteLine("\nAperte qualquer tecla para voltar ao menu princípal.");
            Console.ReadKey();
            Console.Clear();
            break;
        case "5":
            cadastroControler.ExcluirAmbos();
            Console.WriteLine("\nAperte qualquer tecla para voltar ao menu princípal.");
            Console.ReadKey();
            Console.Clear();
            break;            
    }

}


