using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Exam.App.Migrations
{
    /// <inheritdoc />
    public partial class GroceryModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroceryTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasure = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroceryTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroceryBatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Amount = table.Column<double>(type: "double precision", nullable: false),
                    DateOfArrival = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpirationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    GroceryTypeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroceryBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroceryBatches_GroceryTypes_GroceryTypeId",
                        column: x => x.GroceryTypeId,
                        principalTable: "GroceryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GroceryPermissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroceryTypeId = table.Column<int>(type: "integer", nullable: false),
                    AnimalSpeciesId = table.Column<int>(type: "integer", nullable: false),
                    IsPreferred = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroceryPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroceryPermissions_AnimalSpecies_AnimalSpeciesId",
                        column: x => x.AnimalSpeciesId,
                        principalTable: "AnimalSpecies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GroceryPermissions_GroceryTypes_GroceryTypeId",
                        column: x => x.GroceryTypeId,
                        principalTable: "GroceryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroceryBatches_GroceryTypeId",
                table: "GroceryBatches",
                column: "GroceryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GroceryPermissions_AnimalSpeciesId",
                table: "GroceryPermissions",
                column: "AnimalSpeciesId");

            migrationBuilder.CreateIndex(
                name: "IX_GroceryPermissions_GroceryTypeId",
                table: "GroceryPermissions",
                column: "GroceryTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroceryBatches");

            migrationBuilder.DropTable(
                name: "GroceryPermissions");

            migrationBuilder.DropTable(
                name: "GroceryTypes");
        }
    }
}
