using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StellarEventTrackerAPI.Migrations
{
    /// <inheritdoc />
    public partial class UserEventRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "CelestialEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CelestialEvents_UserId",
                table: "CelestialEvents",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CelestialEvents_Users_UserId",
                table: "CelestialEvents",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CelestialEvents_Users_UserId",
                table: "CelestialEvents");

            migrationBuilder.DropIndex(
                name: "IX_CelestialEvents_UserId",
                table: "CelestialEvents");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CelestialEvents");
        }
    }
}
