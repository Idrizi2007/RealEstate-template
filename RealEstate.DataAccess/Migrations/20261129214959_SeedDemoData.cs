using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RealEstate.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Amenities",
                columns: new[] { "Id", "IconClass", "Name" },
                values: new object[,]
                {
                    { 101, "fa-solid fa-elevator", "Ashensor" },
                    { 102, "bi bi-p-square", "Parkim" },
                    { 103, "bi bi-wifi", "Wi-Fi" },
                    { 104, "bi bi-snow", "Kondicioner" },
                    { 105, "bi bi-water", "Pamje nga deti" },
                    { 106, "fa-solid fa-couch", "E mobiluar" },
                    { 107, "bi bi-tree", "Kopsht" },
                    { 108, "bi bi-shield-check", "Siguri 24 orë" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 101, true, "Tiranë" },
                    { 102, true, "Durrës" },
                    { 103, true, "Vlorë" }
                });

            migrationBuilder.InsertData(
                table: "PropertyTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 101, "Apartament" },
                    { 102, "Vilë" },
                    { 103, "Dyqan" },
                    { 104, "Zyrë" }
                });

            migrationBuilder.InsertData(
                table: "Neighbourhoods",
                columns: new[] { "Id", "CityId", "IsActive", "Name" },
                values: new object[,]
                {
                    { 101, 101, true, "Blloku" },
                    { 102, 101, true, "Komuna e Parisit" },
                    { 103, 101, true, "Ali Demi" },
                    { 104, 102, true, "Shëtitorja" },
                    { 105, 102, true, "Plazh" },
                    { 106, 103, true, "Lungomare" },
                    { 107, 103, true, "Uji i Ftohtë" }
                });

            migrationBuilder.InsertData(
                table: "Properties",
                columns: new[] { "Id", "Address", "AreaM2", "Bathrooms", "Bedrooms", "CityId", "CreatedAt", "Deposit", "Description", "Floor", "IsActive", "MinimumTermMonths", "NeighbourhoodId", "PropertyTypeId", "ReferenceCode", "RentPrice", "SalePrice", "Title", "TotalFloors", "YearBuilt" },
                values: new object[,]
                {
                    { 101, null, 96, 2, 2, 101, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), null, "<p>Apartament me shumë dritë në zemër të Bllokut, me dy dhoma gjumi, dy banjo dhe ballkon.</p>", 5, true, null, 101, 101, "AP-101", null, 245000m, "Apartament 2+1 në Bllok", 9, 2019 },
                    { 102, null, 62, 1, 1, 102, new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Utc), 450m, "<p>Apartament 1+1 pranë shëtitores, me ballkon nga deti. Ofrohet për shitje ose me qira.</p>", 6, true, 12, 104, 101, "AP-102", 450m, 98000m, "Apartament 1+1 me pamje nga deti", 8, 2021 },
                    { 103, null, 240, 3, 4, 103, new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Utc), null, "<p>Vilë tre kate me kopsht, parkim dhe pamje të hapur nga gjiri.</p>", null, true, null, 107, 102, "VL-103", null, 420000m, "Vilë me kopsht në Uji i Ftohtë", 3, 2017 },
                    { 104, null, 88, 1, 2, 101, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Utc), 650m, "<p>Apartament i mobiluar, gati për banim, pranë shkollave dhe transportit.</p>", 3, true, 12, 102, 101, "AP-104", 650m, null, "Apartament 2+1 me qira në Komunën e Parisit", 7, 2015 },
                    { 105, null, 74, 1, null, 102, new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Utc), 1800m, "<p>Ambient tregtar me vitrinë të gjerë në një rrugë me shumë kalimtarë.</p>", 0, true, 24, 104, 103, "DQ-105", 900m, null, "Dyqan pranë shëtitores", 6, 2018 },
                    { 106, null, 130, 2, null, 101, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), 2800m, "<p>Zyrë e hapur me dy salla takimesh, ashensor dhe siguri 24 orë.</p>", 4, true, 24, 101, 104, "ZY-106", 1400m, null, "Zyrë moderne në Bllok", 10, 2022 },
                    { 107, null, 118, 2, 3, 101, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Utc), null, "<p>Apartament familjar me tre dhoma gjumi, kuzhinë të veçantë dhe dy ballkone.</p>", 2, true, null, 103, 101, "AP-107", null, 168000m, "Apartament 3+1 në Ali Demi", 6, 2012 },
                    { 108, null, 38, 1, 1, 102, new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Utc), 280m, "<p>Garsoniere e vogël dhe praktike, pak minuta nga plazhi.</p>", 1, true, 6, 105, 101, "AP-108", 280m, null, "Garsoniere pranë plazhit", 5, 2010 },
                    { 109, null, 280, 4, 5, 103, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, "<p>Vilë pranë detit, me tarracë të madhe dhe parkim privat. Aktualisht jo në treg.</p>", null, false, null, 106, 102, "VL-109", null, 560000m, "Vilë dykatëshe në Lungomare", 2, 2020 }
                });

            migrationBuilder.InsertData(
                table: "PropertyAmenities",
                columns: new[] { "AmenityId", "PropertyId" },
                values: new object[,]
                {
                    { 101, 101 },
                    { 102, 101 },
                    { 104, 101 },
                    { 101, 102 },
                    { 105, 102 },
                    { 106, 102 },
                    { 102, 103 },
                    { 105, 103 },
                    { 107, 103 },
                    { 103, 104 },
                    { 104, 104 },
                    { 106, 104 },
                    { 104, 105 },
                    { 101, 106 },
                    { 103, 106 },
                    { 108, 106 },
                    { 101, 107 },
                    { 102, 107 },
                    { 106, 108 },
                    { 102, 109 },
                    { 105, 109 },
                    { 107, 109 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 101, 101 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 102, 101 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 104, 101 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 101, 102 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 105, 102 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 106, 102 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 102, 103 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 105, 103 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 107, 103 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 103, 104 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 104, 104 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 106, 104 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 104, 105 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 101, 106 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 103, 106 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 108, 106 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 101, 107 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 102, 107 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 106, 108 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 102, 109 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 105, 109 });

            migrationBuilder.DeleteData(
                table: "PropertyAmenities",
                keyColumns: new[] { "AmenityId", "PropertyId" },
                keyValues: new object[] { 107, 109 });

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Properties",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Neighbourhoods",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "PropertyTypes",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 103);
        }
    }
}
