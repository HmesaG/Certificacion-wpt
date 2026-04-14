using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionDGII.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEmpresaAndForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpresaId",
                table: "EcfDocuments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rnc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    RazonSocial = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CertificatePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CertificatePassword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Ambiente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Certification"),
                    Activa = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EcfDocuments_EmpresaId",
                table: "EcfDocuments",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Empresas_Rnc",
                table: "Empresas",
                column: "Rnc",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EcfDocuments_Empresas_EmpresaId",
                table: "EcfDocuments",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EcfDocuments_Empresas_EmpresaId",
                table: "EcfDocuments");

            migrationBuilder.DropTable(
                name: "Empresas");

            migrationBuilder.DropIndex(
                name: "IX_EcfDocuments_EmpresaId",
                table: "EcfDocuments");

            migrationBuilder.DropColumn(
                name: "EmpresaId",
                table: "EcfDocuments");
        }
    }
}
