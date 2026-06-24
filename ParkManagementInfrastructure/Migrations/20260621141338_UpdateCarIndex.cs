using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCarIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cars_VehicleRegistrationNumber_VehicleType",
                table: "Cars");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_VehicleRegistrationNumber",
                table: "Cars",
                column: "VehicleRegistrationNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cars_VehicleRegistrationNumber",
                table: "Cars");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_VehicleRegistrationNumber_VehicleType",
                table: "Cars",
                columns: new[] { "VehicleRegistrationNumber", "VehicleType" });
        }
    }
}
