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
    public class TurmaMap : IEntityTypeConfiguration<Turma>
    {
        public void Configure(EntityTypeBuilder<Turma> builder)
        {
            builder.ToTable("TURMA");

            builder.HasKey(p => p.IdTurma);
            builder.Property(t => t.IdTurma).HasColumnName("ID");
            builder.Property(t => t.NomeTurma).HasColumnName("NOME_TURMA");
            builder.Property(t => t.DescricaoTurma).HasColumnName("DESCRICAO");
            builder.Property(t => t.IdProfessorFk).HasColumnName("ID_PROFESSOR");

            builder.HasOne(t => t.Professor)
                   .WithMany(p => p.Turmas) 
                   .HasForeignKey(i => i.IdProfessorFk);
        }
    }
}
