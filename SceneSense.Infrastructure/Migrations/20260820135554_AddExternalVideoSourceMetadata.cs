using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SceneSense.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExternalVideoSourceMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChannelName",
                table: "Videos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalThumbnailUrl",
                table: "Videos",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalVideoId",
                table: "Videos",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasLocalFile",
                table: "Videos",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "Videos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            // Existing YouTube references were stored without a local file. Preserve
            // that distinction when adding the non-nullable compatibility flag.
            migrationBuilder.Sql("""
                UPDATE [Videos]
                SET [HasLocalFile] = CAST(0 AS bit)
                WHERE [SourceType] IN (N'YouTube', N'ExternalUrl')
                  AND ([FilePath] IS NULL OR [FilePath] = N'');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChannelName",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "ExternalThumbnailUrl",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "ExternalVideoId",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "HasLocalFile",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "Videos");
        }
    }
}
