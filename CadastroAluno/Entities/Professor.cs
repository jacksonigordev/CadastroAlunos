using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAluno.Entities
{
    public class Professor
    {

        public Guid IdProfessor { get; set; } = Guid.NewGuid();
        public string? NomeProfessor { get; set; }
        public string? MateriaProfessor { get; set; }
        public ICollection<Turma>? Turmas { get; set; }

    }
}
