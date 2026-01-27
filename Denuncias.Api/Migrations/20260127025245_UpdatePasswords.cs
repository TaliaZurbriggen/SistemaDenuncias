using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denuncias.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM=");

            migrationBuilder.UpdateData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM=");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "1234");

            migrationBuilder.UpdateData(
                table: "UsuariosInternos",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "12345");
        }
    }
}
