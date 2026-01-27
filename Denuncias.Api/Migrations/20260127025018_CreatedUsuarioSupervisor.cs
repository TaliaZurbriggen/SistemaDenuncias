using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreatedUsuarioSupervisor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "UsuariosInternos",
                columns: new[] { "Id", "Apellido", "Email", "Nombre", "PasswordHash", "RolId" },
                values: new object[] { 3, "Gómez", "usuario@supervisor.com", "María", "12345", 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
