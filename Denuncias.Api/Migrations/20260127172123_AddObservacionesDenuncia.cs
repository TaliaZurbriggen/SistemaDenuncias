using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddObservacionesDenuncia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ObservacionesDenuncia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DenunciaId = table.Column<int>(type: "int", nullable: false),
                    UsuarioInternoId = table.Column<int>(type: "int", nullable: false),
                    Texto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObservacionesDenuncia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ObservacionesDenuncia_Denuncias_DenunciaId",
                        column: x => x.DenunciaId,
                        principalTable: "Denuncias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ObservacionesDenuncia_UsuariosInternos_UsuarioInternoId",
                        column: x => x.UsuarioInternoId,
                        principalTable: "UsuariosInternos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ObservacionesDenuncia_DenunciaId",
                table: "ObservacionesDenuncia",
                column: "DenunciaId");

            migrationBuilder.CreateIndex(
                name: "IX_ObservacionesDenuncia_UsuarioInternoId",
                table: "ObservacionesDenuncia",
                column: "UsuarioInternoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ObservacionesDenuncia");
        }
    }
}
