using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class NewUsuarioInterno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "UsuariosInternos",
                columns: new[] { "Id", "Apellido", "Email", "Nombre", "PasswordHash", "RolId" },
                values: new object[] { 2, "Gómez", "mariag@gmail.com", "María", "1234", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
