using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tagger.Core.Migrations;

/// <inheritdoc />
public partial class _20261228144459_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Files",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Path = table.Column<string>(type: "TEXT", nullable: false),
                Size = table.Column<long>(type: "INTEGER", nullable: false),
                LastModified = table.Column<DateTime>(type: "TEXT", nullable: false),
                IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                LastScanId = table.Column<long>(type: "INTEGER", nullable: false),
                SyncStatus = table.Column<int>(type: "INTEGER", nullable: false),
                PendingSize = table.Column<long>(type: "INTEGER", nullable: true),
                PendingLastModified = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Files", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SavedSearches",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                QueryText = table.Column<string>(type: "TEXT", nullable: false),
                FolderPath = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedSearches", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Tags",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tags", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FileTags",
            columns: table => new
            {
                FileId = table.Column<int>(type: "INTEGER", nullable: false),
                TagId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FileTags", x => new { x.FileId, x.TagId });
                table.ForeignKey(
                    name: "FK_FileTags_Files_FileId",
                    column: x => x.FileId,
                    principalTable: "Files",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_FileTags_Tags_TagId",
                    column: x => x.TagId,
                    principalTable: "Tags",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Files_Name",
            table: "Files",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_Files_Path",
            table: "Files",
            column: "Path",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Files_Path_Name",
            table: "Files",
            columns: new[] { "Path", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_FileTags_TagId",
            table: "FileTags",
            column: "TagId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FileTags");

        migrationBuilder.DropTable(
            name: "SavedSearches");

        migrationBuilder.DropTable(
            name: "Files");

        migrationBuilder.DropTable(
            name: "Tags");
    }
}
