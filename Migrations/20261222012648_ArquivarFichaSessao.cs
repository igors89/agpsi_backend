using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agpsi_backend.Migrations
{
    /// <inheritdoc />
    public partial class ArquivarFichaSessao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArquivadaEmUtc",
                table: "Sessoes",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // A versão anterior não sabe distinguir fichas arquivadas das ativas.
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "Sessoes" WHERE "ArquivadaEmUtc" IS NOT NULL) THEN
                        RAISE EXCEPTION 'Há fichas arquivadas. A reversão voltaria a exibir essas fichas no histórico.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropColumn(
                name: "ArquivadaEmUtc",
                table: "Sessoes");
        }
    }
}
