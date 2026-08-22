using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SceneSense.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoSourceAndSummaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceType",
                table: "Videos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "LocalUpload");

            migrationBuilder.AddColumn<string>(
                name: "SourceUrl",
                table: "Videos",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Videos",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SummaryGeneratedAt",
                table: "Videos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SummaryKeyPoints",
                table: "Videos",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Scenes",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SummaryGeneratedAt",
                table: "Scenes",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "SourceType",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "SourceUrl",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "SummaryGeneratedAt",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "SummaryKeyPoints",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Scenes");

            migrationBuilder.DropColumn(
                name: "SummaryGeneratedAt",
                table: "Scenes");
        }
    }
}
