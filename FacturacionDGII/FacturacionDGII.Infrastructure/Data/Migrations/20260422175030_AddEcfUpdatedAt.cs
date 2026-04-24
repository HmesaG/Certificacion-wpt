using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionDGII.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEcfUpdatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "EcfDocuments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "EcfDocuments");
        }
    }
}
