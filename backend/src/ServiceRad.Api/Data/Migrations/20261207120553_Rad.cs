using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceRad.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Rad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Advice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EngineSerialNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DealerId = table.Column<int>(type: "int", nullable: false),
                    AnalystId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    RecommendedCheck = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Advice_AspNetUsers_AnalystId",
                        column: x => x.AnalystId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Advice_Dealers_DealerId",
                        column: x => x.DealerId,
                        principalTable: "Dealers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Advice_Engines_EngineSerialNumber",
                        column: x => x.EngineSerialNumber,
                        principalTable: "Engines",
                        principalColumn: "SerialNumber",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Advice_AnalystId",
                table: "Advice",
                column: "AnalystId");

            migrationBuilder.CreateIndex(
                name: "IX_Advice_DealerId",
                table: "Advice",
                column: "DealerId");

            migrationBuilder.CreateIndex(
                name: "IX_Advice_EngineSerialNumber",
                table: "Advice",
                column: "EngineSerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Advice_Status",
                table: "Advice",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Advice");
        }
    }
}
