using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionDGII.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDgiiChannelFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CanalEnvio",
                table: "EcfDocuments",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoRespuestaDGII",
                table: "EcfDocuments",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoSeguridadeCF",
                table: "EcfDocuments",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstadoRespuestaDGII",
                table: "EcfDocuments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RespuestaDGIIRaw",
                table: "EcfDocuments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanalEnvio",
                table: "EcfDocuments");

            migrationBuilder.DropColumn(
                name: "CodigoRespuestaDGII",
                table: "EcfDocuments");

            migrationBuilder.DropColumn(
                name: "CodigoSeguridadeCF",
                table: "EcfDocuments");

            migrationBuilder.DropColumn(
                name: "EstadoRespuestaDGII",
                table: "EcfDocuments");

            migrationBuilder.DropColumn(
                name: "RespuestaDGIIRaw",
                table: "EcfDocuments");
        }
    }
}
