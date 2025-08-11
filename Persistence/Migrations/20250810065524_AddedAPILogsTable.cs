using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedAPILogsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Reason",
                table: "Requests",
                newName: "Notes");

            migrationBuilder.CreateTable(
                name: "APILogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Request_Timestamp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Request_Method = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Request_URL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Request_Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Response_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Response_Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Response_Time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    User_Id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Caller_IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Error_Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Modified_At = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APILogs", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APILogs");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "Requests",
                newName: "Reason");
        }
    }
}
