using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CadastroAluno.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PROFESSOR",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MATERIA = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROFESSOR", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TURMA",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOME_TURMA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MateriaTurma = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DESCRICAO = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ID_PROFESSOR = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TURMA", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TURMA_PROFESSOR_ID_PROFESSOR",
                        column: x => x.ID_PROFESSOR,
                        principalTable: "PROFESSOR",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TURMA_ID_PROFESSOR",
                table: "TURMA",
                column: "ID_PROFESSOR");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TURMA");

            migrationBuilder.DropTable(
                name: "PROFESSOR");
        }
    }
}
