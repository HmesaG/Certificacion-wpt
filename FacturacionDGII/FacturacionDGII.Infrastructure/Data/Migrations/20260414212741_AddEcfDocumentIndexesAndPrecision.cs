using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionDGII.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEcfDocumentIndexesAndPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TrackId",
                table: "EcfDocuments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TipoEcf",
                table: "EcfDocuments",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2);

            migrationBuilder.CreateIndex(
                name: "IX_EcfDocuments_CreatedAt",
                table: "EcfDocuments",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_EcfDocuments_RncEmisor",
                table: "EcfDocuments",
                column: "RncEmisor");

            migrationBuilder.CreateIndex(
                name: "IX_EcfDocuments_RncEmisor_Status",
                table: "EcfDocuments",
                columns: new[] { "RncEmisor", "EstadoRespuestaDGII" });

            migrationBuilder.CreateIndex(
                name: "IX_EcfDocuments_Status",
                table: "EcfDocuments",
                column: "EstadoRespuestaDGII");

            migrationBuilder.CreateIndex(
                name: "IX_EcfDocuments_TrackId",
                table: "EcfDocuments",
                column: "TrackId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EcfDocuments_CreatedAt",
                table: "EcfDocuments");

            migrationBuilder.DropIndex(
                name: "IX_EcfDocuments_RncEmisor",
                table: "EcfDocuments");

            migrationBuilder.DropIndex(
                name: "IX_EcfDocuments_RncEmisor_Status",
                table: "EcfDocuments");

            migrationBuilder.DropIndex(
                name: "IX_EcfDocuments_Status",
                table: "EcfDocuments");

            migrationBuilder.DropIndex(
                name: "IX_EcfDocuments_TrackId",
                table: "EcfDocuments");

            migrationBuilder.AlterColumn<string>(
                name: "TrackId",
                table: "EcfDocuments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TipoEcf",
                table: "EcfDocuments",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);
        }
    }
}
