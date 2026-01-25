using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ciudadanos",
                columns: new[] { "Id", "Apellido", "Direccion", "Dni", "Email", "Localidad", "Nombre", "Provincia", "Telefono" },
                values: new object[] { 1, "Pérez", "Calle Falsa 123", 12345678, "juan.perez@mail.com", "San Francisco", "Juan", "Córdoba", "3564123456" });

            migrationBuilder.InsertData(
                table: "EstadosDenuncia",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "EnInvestigacion" },
                    { 3, "Archivado" },
                    { 4, "Resuelto" }
                });

            migrationBuilder.InsertData(
                table: "TiposDenuncia",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "", "Robo/Hurto" },
                    { 2, "", "Violencia" },
                    { 3, "", "Corrupción" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ciudadanos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EstadosDenuncia",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EstadosDenuncia",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EstadosDenuncia",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EstadosDenuncia",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TiposDenuncia",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TiposDenuncia",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TiposDenuncia",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
