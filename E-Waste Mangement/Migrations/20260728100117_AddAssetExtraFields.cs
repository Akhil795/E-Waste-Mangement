using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Waste_Management.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetExtraFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssetOtherInfo",
                table: "AssetTypes",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "AssetTypes",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssetOtherInfo",
                table: "AssetTypes");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "AssetTypes");
        }
    }
}
