using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agpsi_backend.Migrations
{
    /// <inheritdoc />
    public partial class ModificandoRelacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Agendamentos_Pacientes_PacienteId",
                table: "Agendamentos");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessoes_Agendamentos_AgendamentoId",
                table: "Sessoes");

            migrationBuilder.DropIndex(
                name: "IX_Sessoes_AgendamentoId",
                table: "Sessoes");

            migrationBuilder.CreateIndex(
                name: "IX_Sessoes_AgendamentoId",
                table: "Sessoes",
                column: "AgendamentoId",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Agendamentos_Status",
                table: "Agendamentos",
                sql: "\"Status\" IN ('agendado', 'realizado', 'cancelado')");

            migrationBuilder.AddForeignKey(
                name: "FK_Agendamentos_Pacientes_PacienteId",
                table: "Agendamentos",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessoes_Agendamentos_AgendamentoId",
                table: "Sessoes",
                column: "AgendamentoId",
                principalTable: "Agendamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Agendamentos_Pacientes_PacienteId",
                table: "Agendamentos");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessoes_Agendamentos_AgendamentoId",
                table: "Sessoes");

            migrationBuilder.DropIndex(
                name: "IX_Sessoes_AgendamentoId",
                table: "Sessoes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Agendamentos_Status",
                table: "Agendamentos");

            migrationBuilder.CreateIndex(
                name: "IX_Sessoes_AgendamentoId",
                table: "Sessoes",
                column: "AgendamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Agendamentos_Pacientes_PacienteId",
                table: "Agendamentos",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessoes_Agendamentos_AgendamentoId",
                table: "Sessoes",
                column: "AgendamentoId",
                principalTable: "Agendamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
