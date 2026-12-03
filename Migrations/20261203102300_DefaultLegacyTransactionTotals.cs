using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PersonalFinanceAPI.Data;

#nullable disable

namespace PersonalFinanceAPI.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261203102300_DefaultLegacyTransactionTotals")]
public partial class DefaultLegacyTransactionTotals : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "TotalIncome",
            table: "Transactions",
            type: "numeric",
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "numeric");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalExpense",
            table: "Transactions",
            type: "numeric",
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "numeric");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "TotalIncome",
            table: "Transactions",
            type: "numeric",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "numeric",
            oldDefaultValue: 0m);

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalExpense",
            table: "Transactions",
            type: "numeric",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "numeric",
            oldDefaultValue: 0m);
    }
}
