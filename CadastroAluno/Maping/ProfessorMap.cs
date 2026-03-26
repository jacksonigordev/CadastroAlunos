using CadastroAluno.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAluno.Maping
{
    public class ProfessorMap : IEntityTypeConfiguration<Professor>
    {
        public void Configure(EntityTypeBuilder<Professor> builder)
        {
            builder.ToTable("PROFESSOR");


            builder.HasKey(p => p.IdProfessor);
            builder.Property(p => p.IdProfessor).HasColumnName("ID");
            builder.Property(p => p.NomeProfessor).HasColumnName("NOME");
            builder.Property(p => p.MateriaProfessor).HasColumnName("MATERIA");
        }
    }
}
