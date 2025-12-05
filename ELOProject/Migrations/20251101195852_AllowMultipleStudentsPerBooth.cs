using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELOProject.Migrations
{
    /// <inheritdoc />
    public partial class AllowMultipleStudentsPerBooth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_TeamId_BoothOrder",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Student_BoothOrder",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "BoothOrder",
                table: "Students",
                newName: "OrderInBooth");

            migrationBuilder.AddColumn<int>(
                name: "BoothNumber",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                table: "Students",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Students_TeamId_BoothNumber_OrderInBooth",
                table: "Students",
                columns: new[] { "TeamId", "BoothNumber", "OrderInBooth" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Student_BoothNumber",
                table: "Students",
                sql: "[BoothNumber] >= 1 AND [BoothNumber] <= 4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_TeamId_BoothNumber_OrderInBooth",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Student_BoothNumber",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "BoothNumber",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "OrderInBooth",
                table: "Students",
                newName: "BoothOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Students_TeamId_BoothOrder",
                table: "Students",
                columns: new[] { "TeamId", "BoothOrder" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Student_BoothOrder",
                table: "Students",
                sql: "[BoothOrder] >= 1 AND [BoothOrder] <= 4");
        }
    }
}
