using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace restaurant_web_app.Migrations
{
    /// <inheritdoc />
    public partial class AlignDatabaseWithErd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Menu",
                table: "Menu");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Menu",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "CreateUserId",
                table: "Meals",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Meals",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "Meals",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Meals",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<decimal>(
                name: "CurrentQuantity",
                table: "Ingredients",
                type: "decimal(18,1)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "CreateUserId",
                table: "Ingredients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Ingredients",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "Ingredients",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Menu",
                table: "Menu",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_MealId_MealCategoryId",
                table: "Menu",
                columns: new[] { "MealId", "MealCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Meals_CreateUserId",
                table: "Meals",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Meals_UpdateUserId",
                table: "Meals",
                column: "UpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_CreateUserId",
                table: "Ingredients",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_UpdateUserId",
                table: "Ingredients",
                column: "UpdateUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredients_Users_CreateUserId",
                table: "Ingredients",
                column: "CreateUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredients_Users_UpdateUserId",
                table: "Ingredients",
                column: "UpdateUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Meals_Users_CreateUserId",
                table: "Meals",
                column: "CreateUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Meals_Users_UpdateUserId",
                table: "Meals",
                column: "UpdateUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredients_Users_CreateUserId",
                table: "Ingredients");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingredients_Users_UpdateUserId",
                table: "Ingredients");

            migrationBuilder.DropForeignKey(
                name: "FK_Meals_Users_CreateUserId",
                table: "Meals");

            migrationBuilder.DropForeignKey(
                name: "FK_Meals_Users_UpdateUserId",
                table: "Meals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Menu",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_Menu_MealId_MealCategoryId",
                table: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_Meals_CreateUserId",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_Meals_UpdateUserId",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_Ingredients_CreateUserId",
                table: "Ingredients");

            migrationBuilder.DropIndex(
                name: "IX_Ingredients_UpdateUserId",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Menu");

            migrationBuilder.DropColumn(
                name: "CreateUserId",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "CreateUserId",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "Ingredients");

            migrationBuilder.AlterColumn<decimal>(
                name: "CurrentQuantity",
                table: "Ingredients",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,1)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Menu",
                table: "Menu",
                columns: new[] { "MealId", "MealCategoryId" });
        }
    }
}
