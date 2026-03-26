using CadastroAluno.Entities;
using CadastroAluno.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace CadastroAluno.Controllers
{
    public class CadastroController
    {

        public void CadastrarProfessor()
        {
            var cadastroProfessor = new Professor();
            var professor = new Professor();
            
            Console.WriteLine("***** Cadastro de Professor *****");
           
            Console.Write("Nome do Professor.......: ");
            cadastroProfessor.NomeProfessor = Console.ReadLine();
            
            Console.Write("Materia do Professor....: ");
            cadastroProfessor.MateriaProfessor = Console.ReadLine();

            Console.WriteLine("Gerando ID professor...");
            Thread.Sleep(1000);

            cadastroProfessor.IdProfessor = Guid.NewGuid();
            Console.WriteLine($"ID do Professor {cadastroProfessor.NomeProfessor}...: {cadastroProfessor.IdProfessor}");   

            var professorRepositorio = new ProfessorRepository();
            professorRepositorio.Add(cadastroProfessor);
            Console.WriteLine("\n***** Professor cadastrado com sucesso! *****");

        }
        public void BuscarProfessor()
        {
            var professorRepository = new ProfessorRepository();
            var professor = professorRepository.GetAll();

            Console.WriteLine("***** Imprimindo Professores *****");
            foreach(var professores in professor)
            {
                Console.WriteLine($"\nID Professor...........: {professores.IdProfessor}");
                Console.WriteLine($"NOME...................: {professores.NomeProfessor}");
                Console.WriteLine($"MATÉRIA................: {professores.MateriaProfessor}");
            }
        }
        public void CadastrarTurma()
        {
            var cadastroTurma = new Turma();
            var turma = cadastroTurma;   
            

            Console.WriteLine("\n***** Cadastro de Turma *****");
            
            Console.Write("Nome da Turma...........: ");
            turma.NomeTurma = Console.ReadLine();

            Console.Write("Matéria da Turma........: ");
            turma.MateriaTurma = Console.ReadLine();

            Console.Write("Descrição da Turma......: ");
            turma.DescricaoTurma = Console.ReadLine();

            Console.Write("Digite o ID do Professor: ");
            turma.IdProfessorFk = Guid.Parse(Console.ReadLine());
            
            var turmaRepository = new TurmaRepository();
            turmaRepository.Add(cadastroTurma);

            Console.WriteLine("***** Turma cadastrada com sucesso! *****");
        }
        public void BuscarTurma()
        {

            var turmaRepository = new TurmaRepository();  
            var turmas = turmaRepository.GetAll();
            var professorRepository = new ProfessorRepository();
            

            foreach (var turma in turmas)
            {
                Console.WriteLine($"\nID Turma...............: {turma.IdTurma}");
                Console.WriteLine($"Nome da Turma..........: {turma.NomeTurma}");
                Console.WriteLine($"Descrição da Turma.....: {turma.DescricaoTurma}");     
                Console.WriteLine("\n***** Professor *****");
                Console.WriteLine($"ID: {turma.Professor.IdProfessor}");
                Console.WriteLine($"Nome: {turma.Professor.NomeProfessor}");
                Console.WriteLine($"Matéria: {turma.Professor.MateriaProfessor}");

            }
        }
        
        public void ExcluirAmbos()
        {
            Console.WriteLine("***** Exclusão de Turmas e Professores *****");
            Console.WriteLine("\nDigite 1 para Excluir Turma ou 2 para Excluir Professor!");
            var opcao = Console.ReadKey(true).KeyChar;       
            
            if (opcao == '1')
            {
                Console.WriteLine("EXLCUSÃO DE TURMA");
                Console.WriteLine("Entre com o ID da TURMA que deseja excluir: ");
                Guid id = Guid.Parse(Console.ReadLine());
                var turmaRepositorio = new TurmaRepository();
                turmaRepositorio.Delete(id);
                Console.WriteLine("Turma excluido com sucesso!");
            }
            else if (opcao == '2')
            {
                Console.WriteLine("EXCLUSÃO DE PROFESSOR");
                Console.WriteLine("Entre com o ID do PROFESSOR que deseja excluir: ");
                Guid id = Guid.Parse(Console.ReadLine());
                var professorRepository = new ProfessorRepository();
                professorRepository.DeleteProfessor(id);
                Console.WriteLine("Professor excluido com sucesso!");
            }


        }

    }
}
