using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DatumDirectory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BlobContainer = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BlobPath = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    EntityStatusId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    AccessLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatumDirectory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DatumDirectoryFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DirectoryId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BlobPath = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    EntityStatusId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatumDirectoryFile", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentVault",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DirectoryFileId = table.Column<int>(type: "int", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DocumentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DownloadDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    HostedConfigurationId = table.Column<int>(type: "int", nullable: true),
                    UserIpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeviceType = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    FileIdsString = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentVault", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentVaultOMAccess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatumDirectoryId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Access = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IndustryRoleId = table.Column<int>(type: "int", nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentVaultOMAccess", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentVaultOMAccessHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentVaultOMAccessId = table.Column<int>(type: "int", nullable: false),
                    PreviousStatus = table.Column<int>(type: "int", nullable: false),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    ChangedBy = table.Column<int>(type: "int", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentVaultOMAccessHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NDATracker",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    IPAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NDASigned = table.Column<bool>(type: "bit", nullable: false),
                    DocId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PDFFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmailTo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    HostedConfigurationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NDATracker", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WPOsdUserPropertiesRelations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    DocId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NDASigned = table.Column<bool>(type: "bit", nullable: false),
                    NDASignedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NDAPDF = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NDAIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DuediligenceRequestStatus = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    DDApproved = table.Column<bool>(type: "bit", nullable: false),
                    DocumentRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Public"),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DdRequestedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DdApprovedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DdApprovedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WPOsdUserPropertiesRelations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DatumDirectory_ParentId",
                table: "DatumDirectory",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_DatumDirectory_PropertyId",
                table: "DatumDirectory",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_DatumDirectory_PropertyId_EntityStatusId",
                table: "DatumDirectory",
                columns: new[] { "PropertyId", "EntityStatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_DatumDirectoryFile_DirectoryId",
                table: "DatumDirectoryFile",
                column: "DirectoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DatumDirectoryFile_PropertyId",
                table: "DatumDirectoryFile",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_DatumDirectoryFile_PropertyId_EntityStatusId",
                table: "DatumDirectoryFile",
                columns: new[] { "PropertyId", "EntityStatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVault_DownloadDateTime",
                table: "DocumentVault",
                column: "DownloadDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVault_PropertyId",
                table: "DocumentVault",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVault_UserId",
                table: "DocumentVault",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVault_UserId_PropertyId",
                table: "DocumentVault",
                columns: new[] { "UserId", "PropertyId" });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultOMAccess_Access",
                table: "DocumentVaultOMAccess",
                column: "Access");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultOMAccess_DatumDirectoryId",
                table: "DocumentVaultOMAccess",
                column: "DatumDirectoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultOMAccess_UserId",
                table: "DocumentVaultOMAccess",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultOMAccess_UserId_DatumDirectoryId",
                table: "DocumentVaultOMAccess",
                columns: new[] { "UserId", "DatumDirectoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultOMAccessHistory_ChangedAt",
                table: "DocumentVaultOMAccessHistory",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultOMAccessHistory_DocumentVaultOMAccessId",
                table: "DocumentVaultOMAccessHistory",
                column: "DocumentVaultOMAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_NDATracker_DocId",
                table: "NDATracker",
                column: "DocId");

            migrationBuilder.CreateIndex(
                name: "IX_NDATracker_PropertyId",
                table: "NDATracker",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_NDATracker_UserId",
                table: "NDATracker",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NDATracker_UserId_PropertyId",
                table: "NDATracker",
                columns: new[] { "UserId", "PropertyId" });

            migrationBuilder.CreateIndex(
                name: "IX_WPOsdUserPropertiesRelations_DuediligenceRequestStatus",
                table: "WPOsdUserPropertiesRelations",
                column: "DuediligenceRequestStatus");

            migrationBuilder.CreateIndex(
                name: "IX_WPOsdUserPropertiesRelations_PropertyId",
                table: "WPOsdUserPropertiesRelations",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_WPOsdUserPropertiesRelations_UserId",
                table: "WPOsdUserPropertiesRelations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WPOsdUserPropertiesRelations_UserId_PropertyId",
                table: "WPOsdUserPropertiesRelations",
                columns: new[] { "UserId", "PropertyId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DatumDirectory");

            migrationBuilder.DropTable(
                name: "DatumDirectoryFile");

            migrationBuilder.DropTable(
                name: "DocumentVault");

            migrationBuilder.DropTable(
                name: "DocumentVaultOMAccess");

            migrationBuilder.DropTable(
                name: "DocumentVaultOMAccessHistory");

            migrationBuilder.DropTable(
                name: "NDATracker");

            migrationBuilder.DropTable(
                name: "WPOsdUserPropertiesRelations");
        }
    }
}
