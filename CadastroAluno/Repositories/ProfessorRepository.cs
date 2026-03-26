using CadastroAluno.Contexts;
using CadastroAluno.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAluno.Repositories
{
    public class ProfessorRepository
    {

        public Professor Add(Professor professor)
        {
            using (var context = new DataContexts())
            {
                context.Add(professor);
                context.SaveChanges();
                return professor;
            }
        }

        public List<Professor> GetAll()
        {
            using (var context = new DataContexts())
            {
                return context.Set<Professor>()
                    .Include(p => p.Turmas)
                    .ToList();
            }
        }

        public Professor GetById(Guid id)
        {
            using (var context = new DataContexts())
            {
                var professor = context.Set<Professor>()
                    .Include(p => p.Turmas)
                    .FirstOrDefault(p => p.IdProfessor == id);

                if (professor == null)
                    throw new ApplicationException("Professor não encontrado.");

                return professor;
            }
        }

        public Professor Update(Professor professor)
        {
            using (var context = new DataContexts())
            {
                var professorExistente = context.Set<Professor>().Find(professor.IdProfessor);

                if (professorExistente == null)
                    throw new ApplicationException("Professor não encontrado.");

                professorExistente.IdProfessor = Guid.NewGuid();
                professorExistente.NomeProfessor = professor.NomeProfessor;
                professorExistente.MateriaProfessor = professor.MateriaProfessor;
                
                context.SaveChanges();

                return professorExistente;
            }
        }

        public Turma Delete(Guid id)
        {
            using (var context = new DataContexts())
            {
                var turmaExistente = context.Set<Turma>().Find(id);
                

                if (turmaExistente == null)
                    throw new ApplicationException("Turma não encontrada.");
                

                context.Remove(turmaExistente);  
                context.SaveChanges();
                return turmaExistente;
            }
        }
        public Professor DeleteProfessor(Guid id)
        {
            using (var context = new DataContexts())
            {
                var professorExistente = context.Set<Professor>().Find(id);

                if (professorExistente == null)
                    throw new ApplicationException("Professor não encontrado.");

                context.Remove(professorExistente);
                context.SaveChanges();
                return professorExistente;
            }
        }

    }
}
