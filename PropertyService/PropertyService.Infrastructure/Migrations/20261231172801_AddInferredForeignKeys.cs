using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInferredForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_PropertyAddress_Property_PropertyId",
                table: "PropertyAddress",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyAgents_Property_PropertyId",
                table: "PropertyAgents",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyFinancialDetails_Property_PropertyId",
                table: "PropertyFinancialDetails",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyHighlights_Property_PropertyId",
                table: "PropertyHighlights",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyListingSetting_Property_PropertyId",
                table: "PropertyListingSetting",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FavoriteProperty_Property_PropertyId",
                table: "FavoriteProperty",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OeplPropertyTracker_Property_PropertyId",
                table: "OeplPropertyTracker",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TourRequests_Property_PropertyId",
                table: "TourRequests",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_PropertyId",
                table: "UserNotifications",
                column: "PropertyId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserNotifications_Property_PropertyId",
                table: "UserNotifications",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentVaultListingPageAccess_Property_PropertyId",
                table: "DocumentVaultListingPageAccess",
                column: "PropertyId",
                principalTable: "Property",
                principalColumn: "Id");

            migrationBuilder.CreateTable(
                name: "PropertyPressRelease",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    IsPressReleaseFile = table.Column<int>(type: "int", nullable: false),
                    PressReleaseFile = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    PressReleaseLink = table.Column<string>(type: "nvarchar(1000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyPressRelease", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyPressRelease_Property_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Property",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyPressRelease_PropertyId",
                table: "PropertyPressRelease",
                column: "PropertyId");

            migrationBuilder.CreateTable(
                name: "PressreleaseHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(1000)", nullable: false),
                    IP = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfigurationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PressreleaseHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PressreleaseHistory_Property_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Property",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PressreleaseHistory_PropertyId",
                table: "PressreleaseHistory",
                column: "PropertyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PressreleaseHistory");

            migrationBuilder.DropTable(
                name: "PropertyPressRelease");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentVaultListingPageAccess_Property_PropertyId",
                table: "DocumentVaultListingPageAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_UserNotifications_Property_PropertyId",
                table: "UserNotifications");

            migrationBuilder.DropIndex(
                name: "IX_UserNotifications_PropertyId",
                table: "UserNotifications");

            migrationBuilder.DropForeignKey(
                name: "FK_TourRequests_Property_PropertyId",
                table: "TourRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_OeplPropertyTracker_Property_PropertyId",
                table: "OeplPropertyTracker");

            migrationBuilder.DropForeignKey(
                name: "FK_FavoriteProperty_Property_PropertyId",
                table: "FavoriteProperty");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyListingSetting_Property_PropertyId",
                table: "PropertyListingSetting");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyHighlights_Property_PropertyId",
                table: "PropertyHighlights");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyFinancialDetails_Property_PropertyId",
                table: "PropertyFinancialDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyAgents_Property_PropertyId",
                table: "PropertyAgents");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyAddress_Property_PropertyId",
                table: "PropertyAddress");
        }
    }
}
