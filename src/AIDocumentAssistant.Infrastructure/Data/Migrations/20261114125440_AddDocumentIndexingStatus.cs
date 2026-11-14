using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIDocumentAssistant.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentIndexingStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IndexingStatus",
                table: "Documents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IndexingStatus",
                table: "Documents");
        }
    }
}
