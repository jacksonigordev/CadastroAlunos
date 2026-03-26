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
    public class TurmaRepository
    {
        public Turma Add(Turma turma)
        {
            using (var context = new DataContexts())
            {
                context.Add(turma);
                context.SaveChanges();
                return turma;
            }
        }

        public List<Turma> GetAll()
        {
            using (var context = new DataContexts())
            {
                return context.Set<Turma>()
                    .Include(t => t.Professor)
                    .ToList();
            }
        }

        public Turma GetById(Guid id)
        {
            using (var context = new DataContexts())
            {
                var turma = context.Set<Turma>().Find(id);

                if (turma == null)
                    throw new ApplicationException("Turma não encontrada.");

                return turma;
            }
        }

        public Turma Update(Turma turma)
        {
            using (var context = new DataContexts())
            {
                var turmaExistente = context.Set<Turma>().Find(turma.IdTurma);

                if (turmaExistente == null)
                    throw new ApplicationException("Turma não encontrada.");

                turmaExistente.NomeTurma = turma.NomeTurma;
                turmaExistente.DescricaoTurma = turma.DescricaoTurma;
                turmaExistente.MateriaTurma = turma.MateriaTurma;
                turmaExistente.Professor = turma.Professor;
                context.SaveChanges();

                return turmaExistente;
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
    }
}
