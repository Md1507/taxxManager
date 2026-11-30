using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddForecastNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "DisplayNameEncrypted",
                table: "ForecastDocuments",
                type: "BLOB",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "NameUpdatedAtUtc",
                table: "ForecastDocuments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NameVersion",
                table: "ForecastDocuments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayNameEncrypted",
                table: "ForecastDocuments");

            migrationBuilder.DropColumn(
                name: "NameUpdatedAtUtc",
                table: "ForecastDocuments");

            migrationBuilder.DropColumn(
                name: "NameVersion",
                table: "ForecastDocuments");
        }
    }
}
