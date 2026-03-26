using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAluno.Entities
{
    public class Turma
    {

        public Guid IdTurma { get; set; } = Guid.NewGuid();    
        public string NomeTurma { get; set; }
        public string MateriaTurma { get; set; }
        public string DescricaoTurma { get; set; }


   
            
        public Guid IdProfessorFk { get; set; }
        public Professor? Professor { get; set; }
      


    }
}
