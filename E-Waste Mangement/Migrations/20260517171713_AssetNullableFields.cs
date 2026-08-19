using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Waste_Management.Migrations
{
    /// <inheritdoc />
    public partial class AssetNullableFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SerialNo",
                table: "Assets",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SapAssetId",
                table: "Assets",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_StoreId",
                table: "Assets",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Stores_StoreId",
                table: "Assets",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Stores_StoreId",
                table: "Assets");

            migrationBuilder.DropIndex(
                name: "IX_Assets_StoreId",
                table: "Assets");

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "SerialNo",
                keyValue: null,
                column: "SerialNo",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNo",
                table: "Assets",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "SapAssetId",
                keyValue: null,
                column: "SapAssetId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SapAssetId",
                table: "Assets",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
