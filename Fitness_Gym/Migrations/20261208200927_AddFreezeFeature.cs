using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitness_Gym.Migrations
{
    /// <inheritdoc />
    public partial class AddFreezeFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FrozenDays",
                table: "Memberships",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsFrozen",
                table: "Memberships",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FrozenDays",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "IsFrozen",
                table: "Memberships");
        }
    }
}
