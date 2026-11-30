using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RealEstate.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoPhotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PropertyImages",
                columns: new[] { "Id", "AltText", "ImageUrl", "IsPrimary", "PropertyId", "SortOrder" },
                values: new object[,]
                {
                    { 101, "Pamje nga jashtë", "/images/seed/101-1.svg", true, 101, 0 },
                    { 102, "Dhoma e ndenjes", "/images/seed/101-2.svg", false, 101, 1 },
                    { 103, "Kuzhina", "/images/seed/101-3.svg", false, 101, 2 },
                    { 104, "Pamje nga jashtë", "/images/seed/102-1.svg", true, 102, 0 },
                    { 105, "Dhoma e ndenjes", "/images/seed/102-2.svg", false, 102, 1 },
                    { 106, "Dhoma e gjumit", "/images/seed/102-3.svg", false, 102, 2 },
                    { 107, "Pamje nga jashtë", "/images/seed/103-1.svg", true, 103, 0 },
                    { 108, "Dhoma e ndenjes", "/images/seed/103-2.svg", false, 103, 1 },
                    { 109, "Dhoma e gjumit", "/images/seed/103-3.svg", false, 103, 2 },
                    { 110, "Pamje nga jashtë", "/images/seed/104-1.svg", true, 104, 0 },
                    { 111, "Dhoma e ndenjes", "/images/seed/104-2.svg", false, 104, 1 },
                    { 112, "Kuzhina", "/images/seed/104-3.svg", false, 104, 2 },
                    { 113, "Pamje nga jashtë", "/images/seed/105-1.svg", true, 105, 0 },
                    { 114, "Brenda dyqanit", "/images/seed/105-2.svg", false, 105, 1 },
                    { 115, "Pamje nga jashtë", "/images/seed/106-1.svg", true, 106, 0 },
                    { 116, "Brenda zyrës", "/images/seed/106-2.svg", false, 106, 1 },
                    { 117, "Pamje nga jashtë", "/images/seed/107-1.svg", true, 107, 0 },
                    { 118, "Dhoma e ndenjes", "/images/seed/107-2.svg", false, 107, 1 },
                    { 119, "Dhoma e gjumit", "/images/seed/107-3.svg", false, 107, 2 },
                    { 120, "Pamje nga jashtë", "/images/seed/108-1.svg", true, 108, 0 },
                    { 121, "Dhoma e gjumit", "/images/seed/108-2.svg", false, 108, 1 },
                    { 122, "Kuzhina", "/images/seed/108-3.svg", false, 108, 2 },
                    { 123, "Pamje nga jashtë", "/images/seed/109-1.svg", true, 109, 0 },
                    { 124, "Dhoma e ndenjes", "/images/seed/109-2.svg", false, 109, 1 },
                    { 125, "Kuzhina", "/images/seed/109-3.svg", false, 109, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "PropertyImages",
                keyColumn: "Id",
                keyValue: 125);
        }
    }
}
