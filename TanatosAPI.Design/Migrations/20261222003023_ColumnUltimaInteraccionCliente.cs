using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TanatosAPI.Design.Migrations
{
    /// <inheritdoc />
    public partial class ColumnUltimaInteraccionCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ultima_interaccion",
                schema: "tanatos",
                table: "cliente",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha en la que se efectuó la última interacción con el cliente.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ultima_interaccion",
                schema: "tanatos",
                table: "cliente");
        }
    }
}
