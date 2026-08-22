using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SceneSense.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoSlug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Videos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_Slug",
                table: "Videos",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Videos_Slug",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Videos");
        }
    }
}
