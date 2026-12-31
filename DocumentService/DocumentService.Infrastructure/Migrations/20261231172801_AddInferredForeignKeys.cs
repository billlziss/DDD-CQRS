using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInferredForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_DatumDirectory_DatumDirectory_ParentId",
                table: "DatumDirectory",
                column: "ParentId",
                principalTable: "DatumDirectory",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DatumDirectoryFile_DatumDirectory_DirectoryId",
                table: "DatumDirectoryFile",
                column: "DirectoryId",
                principalTable: "DatumDirectory",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVault_DirectoryFileId",
                table: "DocumentVault",
                column: "DirectoryFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentVault_DatumDirectoryFile_DirectoryFileId",
                table: "DocumentVault",
                column: "DirectoryFileId",
                principalTable: "DatumDirectoryFile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentVaultOMAccess_DatumDirectory_DatumDirectoryId",
                table: "DocumentVaultOMAccess",
                column: "DatumDirectoryId",
                principalTable: "DatumDirectory",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentVaultOMAccessHistory_DocumentVaultOMAccess_DocumentVaultOMAccessId",
                table: "DocumentVaultOMAccessHistory",
                column: "DocumentVaultOMAccessId",
                principalTable: "DocumentVaultOMAccess",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentVaultOMAccessHistory_DocumentVaultOMAccess_DocumentVaultOMAccessId",
                table: "DocumentVaultOMAccessHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentVaultOMAccess_DatumDirectory_DatumDirectoryId",
                table: "DocumentVaultOMAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentVault_DatumDirectoryFile_DirectoryFileId",
                table: "DocumentVault");

            migrationBuilder.DropIndex(
                name: "IX_DocumentVault_DirectoryFileId",
                table: "DocumentVault");

            migrationBuilder.DropForeignKey(
                name: "FK_DatumDirectoryFile_DatumDirectory_DirectoryId",
                table: "DatumDirectoryFile");

            migrationBuilder.DropForeignKey(
                name: "FK_DatumDirectory_DatumDirectory_ParentId",
                table: "DatumDirectory");
        }
    }
}
