using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PersonalFinanceAPI.Data;

#nullable disable

namespace PersonalFinanceAPI.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261203101300_AddCategoryAndTransactionOwners")]
public partial class AddCategoryAndTransactionOwners : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "UserId",
            table: "Categories",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Categories_UserId",
            table: "Categories",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id");

        migrationBuilder.AddColumn<int>(
            name: "UserId",
            table: "Transactions",
            type: "integer",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE "Transactions" AS transaction
            SET "UserId" = wallet."UserId"
            FROM "Wallets" AS wallet
            WHERE transaction."WalletId" = wallet."Id";
            """);

        migrationBuilder.AlterColumn<int>(
            name: "UserId",
            table: "Transactions",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_UserId",
            table: "Transactions",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Users_UserId",
            table: "Transactions",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Users_UserId",
            table: "Transactions");

        migrationBuilder.DropIndex(
            name: "IX_Transactions_UserId",
            table: "Transactions");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Transactions");

        migrationBuilder.DropForeignKey(
            name: "FK_Categories_Users_UserId",
            table: "Categories");

        migrationBuilder.DropIndex(
            name: "IX_Categories_UserId",
            table: "Categories");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Categories");
    }
}
