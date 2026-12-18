using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitness_Gym.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraintToSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScheduleSlots_TrainerCode",
                table: "ScheduleSlots");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleSlots_TrainerCode_SlotDate_StartTime",
                table: "ScheduleSlots",
                columns: new[] { "TrainerCode", "SlotDate", "StartTime" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScheduleSlots_TrainerCode_SlotDate_StartTime",
                table: "ScheduleSlots");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleSlots_TrainerCode",
                table: "ScheduleSlots",
                column: "TrainerCode");
        }
    }
}
