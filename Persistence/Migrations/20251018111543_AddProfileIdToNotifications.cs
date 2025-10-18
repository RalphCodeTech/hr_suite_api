using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileIdToNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProfileId",
                table: "NotificationTokens",
                type: "int",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTokens_ProfileId_FcmToken",
                table: "NotificationTokens",
                columns: new[] { "ProfileId", "FcmToken" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationTokens_Profiles_ProfileId",
                table: "NotificationTokens",
                column: "ProfileId",
                principalTable: "Profiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotificationTokens_Profiles_ProfileId",
                table: "NotificationTokens");

            migrationBuilder.DropIndex(
                name: "IX_NotificationTokens_ProfileId_FcmToken",
                table: "NotificationTokens");

            migrationBuilder.DropColumn(
                name: "ProfileId",
                table: "NotificationTokens");
        }
    }
}
