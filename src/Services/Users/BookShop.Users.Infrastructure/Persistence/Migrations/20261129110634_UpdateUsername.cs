using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookShop.Users.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261129110634_UpdateUsername : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "user_name",
            schema: "users",
            table: "users",
            newName: "username");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "username",
            schema: "users",
            table: "users",
            newName: "user_name");
    }
}
