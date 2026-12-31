using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiKeyService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInferredForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_ScopeDefinitions_ScopeActions_ActionId",
                table: "ScopeDefinitions",
                column: "ActionId",
                principalTable: "ScopeActions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ScopeDefinitions_ScopeResources_ResourceId",
                table: "ScopeDefinitions",
                column: "ResourceId",
                principalTable: "ScopeResources",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScopeDefinitions_ScopeResources_ResourceId",
                table: "ScopeDefinitions");

            migrationBuilder.DropForeignKey(
                name: "FK_ScopeDefinitions_ScopeActions_ActionId",
                table: "ScopeDefinitions");
        }
    }
}
