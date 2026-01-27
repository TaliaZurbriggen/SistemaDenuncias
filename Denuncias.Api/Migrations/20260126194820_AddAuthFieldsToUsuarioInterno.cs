using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthFieldsToUsuarioInterno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "UsuariosInternos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "123");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "UsuariosInternos");
        }
    }
}
