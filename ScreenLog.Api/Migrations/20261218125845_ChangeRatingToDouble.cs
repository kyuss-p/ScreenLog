using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScreenLog.Api.Migrations;

/// <inheritdoc />
public partial class _20261218125845_ChangeRatingToDouble : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(
            name: "Rating",
            table: "WatchlistEntries",
            type: "REAL",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "INTEGER",
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "Rating",
            table: "WatchlistEntries",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(double),
            oldType: "REAL",
            oldNullable: true);
    }
}
