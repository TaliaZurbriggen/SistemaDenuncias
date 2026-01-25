using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreationUsuarioInterno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Operador judicial" },
                    { 2, "Supervisor" }
                });

            migrationBuilder.InsertData(
                table: "UsuariosInternos",
                columns: new[] { "Id", "Apellido", "Email", "Nombre", "RolId" },
                values: new object[] { 1, "Gómez", "mariagomez@gmail.com", "María", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
