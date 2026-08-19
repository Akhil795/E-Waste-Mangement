using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Waste_Management.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLocationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationsId",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_LocationsId",
                table: "Locations",
                column: "LocationsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Locations_LocationsId",
                table: "Locations",
                column: "LocationsId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Locations_LocationsId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_LocationsId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "LocationsId",
                table: "Locations");
        }
    }
}
