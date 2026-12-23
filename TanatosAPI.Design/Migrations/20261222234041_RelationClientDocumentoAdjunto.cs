using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TanatosAPI.Design.Migrations
{
    /// <inheritdoc />
    public partial class RelationClientDocumentoAdjunto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "id_cliente",
                schema: "tanatos",
                table: "documento_adjunto",
                type: "bigint",
                nullable: true,
                comment: "Identificador del cliente asociado al documento.");

            migrationBuilder.CreateIndex(
                name: "IX_documento_adjunto_id_cliente",
                schema: "tanatos",
                table: "documento_adjunto",
                column: "id_cliente");

            migrationBuilder.AddForeignKey(
                name: "FK_documento_adjunto_cliente_id_cliente",
                schema: "tanatos",
                table: "documento_adjunto",
                column: "id_cliente",
                principalSchema: "tanatos",
                principalTable: "cliente",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_documento_adjunto_cliente_id_cliente",
                schema: "tanatos",
                table: "documento_adjunto");

            migrationBuilder.DropIndex(
                name: "IX_documento_adjunto_id_cliente",
                schema: "tanatos",
                table: "documento_adjunto");

            migrationBuilder.DropColumn(
                name: "id_cliente",
                schema: "tanatos",
                table: "documento_adjunto");
        }
    }
}
