using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceRad.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BradskaOchSvarsdatum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DueDate",
                table: "Advice",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "Urgency",
                table: "Advice",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "Normal");

            // Råd som skapades före US-1.2 får brådskan Normal och svarsdatum tio dagar efter att de skapades.
            migrationBuilder.Sql("UPDATE Advice SET DueDate = DATEADD(day, 10, CAST(CreatedAt AS date))");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Advice");

            migrationBuilder.DropColumn(
                name: "Urgency",
                table: "Advice");
        }
    }
}
