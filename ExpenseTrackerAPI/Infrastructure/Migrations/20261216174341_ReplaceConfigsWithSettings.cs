using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ExpenseTrackerAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceConfigsWithSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Configs");

            migrationBuilder.AlterColumn<string>(
                name: "Symbol",
                table: "Currency",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Currency",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "CultureCode",
                table: "Currency",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Acronym",
                table: "Currency",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    DefaultCurrencyCode = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    DateFormat = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Timezone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DefaultPageSize = table.Column<int>(type: "integer", nullable: false),
                    UseFtp = table.Column<bool>(type: "boolean", nullable: false),
                    FtpServer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    FtpPort = table.Column<int>(type: "integer", nullable: true),
                    FtpUsername = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    UseSmtp = table.Column<bool>(type: "boolean", nullable: false),
                    SmtpServer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    SmtpPort = table.Column<int>(type: "integer", nullable: true),
                    SmtpUsername = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    UseFolder = table.Column<bool>(type: "boolean", nullable: false),
                    FolderAddress = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                    table.CheckConstraint("CK_Settings_Singleton", "\"Id\" = 1");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Currency_Acronym",
                table: "Currency",
                column: "Acronym",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Currency_Acronym",
                table: "Currency");

            migrationBuilder.AlterColumn<string>(
                name: "Symbol",
                table: "Currency",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Currency",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CultureCode",
                table: "Currency",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Acronym",
                table: "Currency",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3);

            migrationBuilder.CreateTable(
                name: "Configs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DefaultCurrencyId = table.Column<int>(type: "integer", nullable: true),
                    DateFormat = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    DateOfCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DefaultExportSetting = table.Column<int>(type: "integer", nullable: false),
                    DefaultPaginationSize = table.Column<int>(type: "integer", nullable: false),
                    EnableDiscounts = table.Column<bool>(type: "boolean", nullable: false),
                    EnableMultiCurrency = table.Column<bool>(type: "boolean", nullable: false),
                    FolderAddress = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    FtpPassword = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    FtpPort = table.Column<int>(type: "integer", nullable: true),
                    FtpServer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    FtpUsername = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SmtpPassword = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    SmtpPort = table.Column<int>(type: "integer", nullable: true),
                    SmtpServer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    SmtpUsername = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Timezone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UseFolder = table.Column<bool>(type: "boolean", nullable: false),
                    UseFtp = table.Column<bool>(type: "boolean", nullable: false),
                    UseSmtp = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Configs_Currency_DefaultCurrencyId",
                        column: x => x.DefaultCurrencyId,
                        principalTable: "Currency",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Configs_DefaultCurrencyId",
                table: "Configs",
                column: "DefaultCurrencyId");
        }
    }
}
