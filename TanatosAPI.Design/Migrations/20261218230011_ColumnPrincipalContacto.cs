using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TanatosAPI.Design.Migrations
{
    /// <inheritdoc />
    public partial class ColumnPrincipalContacto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "principal",
                schema: "tanatos",
                table: "contacto",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "Identifica si es un contacto principal.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "principal",
                schema: "tanatos",
                table: "contacto");
        }
    }
}
