using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInferredForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_ConfigurationId",
                table: "Users",
                column: "ConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Configurations_ConfigurationId",
                table: "Users",
                column: "ConfigurationId",
                principalTable: "Configurations",
                principalColumn: "ConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_Users_AssociatedUserId",
                table: "Configurations",
                column: "AssociatedUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserAddressDetails_UserId",
                table: "UserAddressDetails",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserAddressDetails_Users_UserId",
                table: "UserAddressDetails",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResets_UserId",
                table: "PasswordResets",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PasswordResets_Users_UserId",
                table: "PasswordResets",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCheck_UserId",
                table: "UserOtpCheck",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserOtpCheck_Users_UserId",
                table: "UserOtpCheck",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCheckHistory_UserId",
                table: "UserOtpCheckHistory",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserOtpCheckHistory_Users_UserId",
                table: "UserOtpCheckHistory",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserVerification_UserId",
                table: "UserVerification",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVerification_Users_UserId",
                table: "UserVerification",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserVerification_ConfigurationId",
                table: "UserVerification",
                column: "ConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVerification_Configurations_ConfigurationId",
                table: "UserVerification",
                column: "ConfigurationId",
                principalTable: "Configurations",
                principalColumn: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserVerification_HostedConfigurationId",
                table: "UserVerification",
                column: "HostedConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVerification_Configurations_HostedConfigurationId",
                table: "UserVerification",
                column: "HostedConfigurationId",
                principalTable: "Configurations",
                principalColumn: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserContactMapping_ConfigurationId",
                table: "UserContactMapping",
                column: "ConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserContactMapping_Configurations_ConfigurationId",
                table: "UserContactMapping",
                column: "ConfigurationId",
                principalTable: "Configurations",
                principalColumn: "ConfigurationId");

            migrationBuilder.CreateTable(
                name: "UserWatermark",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserWatermark", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserWatermark_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserWatermark_LastModifiedAt",
                table: "UserWatermark",
                column: "LastModifiedAt");

            migrationBuilder.Sql(@"EXEC(N'
CREATE TRIGGER [dbo].[trg_Users_To_UserWatermark] ON [dbo].[Users]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE w SET LastModifiedAt = GETUTCDATE()
    FROM [dbo].[UserWatermark] w
    INNER JOIN inserted i ON i.Id = w.UserId;

    INSERT INTO [dbo].[UserWatermark] (UserId, LastModifiedAt)
    SELECT i.Id, GETUTCDATE()
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM [dbo].[UserWatermark] w WHERE w.UserId = i.Id);
END');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER [dbo].[trg_Users_To_UserWatermark];");

            migrationBuilder.DropTable(
                name: "UserWatermark");

            migrationBuilder.DropForeignKey(
                name: "FK_UserContactMapping_Configurations_ConfigurationId",
                table: "UserContactMapping");

            migrationBuilder.DropIndex(
                name: "IX_UserContactMapping_ConfigurationId",
                table: "UserContactMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_UserVerification_Configurations_HostedConfigurationId",
                table: "UserVerification");

            migrationBuilder.DropIndex(
                name: "IX_UserVerification_HostedConfigurationId",
                table: "UserVerification");

            migrationBuilder.DropForeignKey(
                name: "FK_UserVerification_Configurations_ConfigurationId",
                table: "UserVerification");

            migrationBuilder.DropIndex(
                name: "IX_UserVerification_ConfigurationId",
                table: "UserVerification");

            migrationBuilder.DropForeignKey(
                name: "FK_UserVerification_Users_UserId",
                table: "UserVerification");

            migrationBuilder.DropIndex(
                name: "IX_UserVerification_UserId",
                table: "UserVerification");

            migrationBuilder.DropForeignKey(
                name: "FK_UserOtpCheckHistory_Users_UserId",
                table: "UserOtpCheckHistory");

            migrationBuilder.DropIndex(
                name: "IX_UserOtpCheckHistory_UserId",
                table: "UserOtpCheckHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_UserOtpCheck_Users_UserId",
                table: "UserOtpCheck");

            migrationBuilder.DropIndex(
                name: "IX_UserOtpCheck_UserId",
                table: "UserOtpCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_PasswordResets_Users_UserId",
                table: "PasswordResets");

            migrationBuilder.DropIndex(
                name: "IX_PasswordResets_UserId",
                table: "PasswordResets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAddressDetails_Users_UserId",
                table: "UserAddressDetails");

            migrationBuilder.DropIndex(
                name: "IX_UserAddressDetails_UserId",
                table: "UserAddressDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Configurations_Users_AssociatedUserId",
                table: "Configurations");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Configurations_ConfigurationId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ConfigurationId",
                table: "Users");
        }
    }
}
