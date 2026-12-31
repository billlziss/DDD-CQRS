using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContentService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInferredForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_InsightPageTracking_InsightId",
                table: "InsightPageTracking",
                column: "InsightId");

            migrationBuilder.AddForeignKey(
                name: "FK_InsightPageTracking_WPPosts_InsightId",
                table: "InsightPageTracking",
                column: "InsightId",
                principalTable: "WPPosts",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_InsightDocumentTracking_InsightId",
                table: "InsightDocumentTracking",
                column: "InsightId");

            migrationBuilder.AddForeignKey(
                name: "FK_InsightDocumentTracking_WPPosts_InsightId",
                table: "InsightDocumentTracking",
                column: "InsightId",
                principalTable: "WPPosts",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_InsightsPageTrackHistory_InsightId",
                table: "InsightsPageTrackHistory",
                column: "InsightId");

            migrationBuilder.AddForeignKey(
                name: "FK_InsightsPageTrackHistory_WPPosts_InsightId",
                table: "InsightsPageTrackHistory",
                column: "InsightId",
                principalTable: "WPPosts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsightsPageTrackHistory_WPPosts_InsightId",
                table: "InsightsPageTrackHistory");

            migrationBuilder.DropIndex(
                name: "IX_InsightsPageTrackHistory_InsightId",
                table: "InsightsPageTrackHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_InsightDocumentTracking_WPPosts_InsightId",
                table: "InsightDocumentTracking");

            migrationBuilder.DropIndex(
                name: "IX_InsightDocumentTracking_InsightId",
                table: "InsightDocumentTracking");

            migrationBuilder.DropForeignKey(
                name: "FK_InsightPageTracking_WPPosts_InsightId",
                table: "InsightPageTracking");

            migrationBuilder.DropIndex(
                name: "IX_InsightPageTracking_InsightId",
                table: "InsightPageTracking");
        }
    }
}
