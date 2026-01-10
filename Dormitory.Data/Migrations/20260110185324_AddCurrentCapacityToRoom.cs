using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dormitory.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentCapacityToRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentCapacity",
                table: "Rooms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentCapacity",
                table: "Rooms");
        }
    }
}
