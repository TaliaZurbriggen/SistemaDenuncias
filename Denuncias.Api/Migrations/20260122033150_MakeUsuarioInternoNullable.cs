using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class MakeUsuarioInternoNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistorialesEstados_UsuariosInternos_UsuarioInternoId",
                table: "HistorialesEstados");

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioInternoId",
                table: "HistorialesEstados",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_HistorialesEstados_UsuariosInternos_UsuarioInternoId",
                table: "HistorialesEstados",
                column: "UsuarioInternoId",
                principalTable: "UsuariosInternos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistorialesEstados_UsuariosInternos_UsuarioInternoId",
                table: "HistorialesEstados");

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioInternoId",
                table: "HistorialesEstados",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_HistorialesEstados_UsuariosInternos_UsuarioInternoId",
                table: "HistorialesEstados",
                column: "UsuarioInternoId",
                principalTable: "UsuariosInternos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
