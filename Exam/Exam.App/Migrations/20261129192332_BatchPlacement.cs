using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exam.App.Migrations
{
    /// <inheritdoc />
    public partial class BatchPlacement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CageId",
                table: "GroceryBatches",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlacedAt",
                table: "GroceryBatches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroceryBatches_CageId",
                table: "GroceryBatches",
                column: "CageId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroceryBatches_Cages_CageId",
                table: "GroceryBatches",
                column: "CageId",
                principalTable: "Cages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroceryBatches_Cages_CageId",
                table: "GroceryBatches");

            migrationBuilder.DropIndex(
                name: "IX_GroceryBatches_CageId",
                table: "GroceryBatches");

            migrationBuilder.DropColumn(
                name: "CageId",
                table: "GroceryBatches");

            migrationBuilder.DropColumn(
                name: "PlacedAt",
                table: "GroceryBatches");
        }
    }
}
