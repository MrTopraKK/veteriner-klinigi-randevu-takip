using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinerKlinigi.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClinicVeterinarianRoster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Veterinarians SET Name = 'Toprak Karataş' WHERE Id = 1 AND Name = 'Ece Kaya';");
            migrationBuilder.Sql("UPDATE Veterinarians SET Name = 'Adnan Karadağ' WHERE Id = 2 AND Name = 'Deniz Arslan';");

            migrationBuilder.InsertData(
                table: "Veterinarians",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { 1001, "Rana Kaya", null },
                    { 1002, "Celal Düzgün", null }
                });

            migrationBuilder.InsertData(
                table: "VeterinarianHours",
                columns: new[] { "Id", "Day", "EndsAt", "StartsAt", "VeterinarianId" },
                values: new object[,]
                {
                    { 10001, 1, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1001 },
                    { 10002, 2, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1001 },
                    { 10003, 3, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1001 },
                    { 10004, 4, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1001 },
                    { 10005, 5, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1001 },
                    { 10006, 6, new TimeOnly(13, 0, 0), new TimeOnly(10, 0, 0), 1001 },
                    { 10007, 1, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1002 },
                    { 10008, 2, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1002 },
                    { 10009, 3, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1002 },
                    { 10010, 4, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1002 },
                    { 10011, 5, new TimeOnly(16, 0, 0), new TimeOnly(10, 0, 0), 1002 },
                    { 10012, 6, new TimeOnly(13, 0, 0), new TimeOnly(10, 0, 0), 1002 }
                });

            migrationBuilder.InsertData(
                table: "VeterinarianServices",
                columns: new[] { "ClinicServiceId", "VeterinarianId" },
                values: new object[,]
                {
                    { 1, 1001 },
                    { 1, 1002 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10001);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10002);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10003);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10004);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10005);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10006);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10007);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10008);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10009);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10010);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10011);

            migrationBuilder.DeleteData(
                table: "VeterinarianHours",
                keyColumn: "Id",
                keyValue: 10012);

            migrationBuilder.DeleteData(
                table: "VeterinarianServices",
                keyColumns: new[] { "ClinicServiceId", "VeterinarianId" },
                keyValues: new object[] { 1, 1001 });

            migrationBuilder.DeleteData(
                table: "VeterinarianServices",
                keyColumns: new[] { "ClinicServiceId", "VeterinarianId" },
                keyValues: new object[] { 1, 1002 });

            migrationBuilder.DeleteData(
                table: "Veterinarians",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Veterinarians",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.Sql("UPDATE Veterinarians SET Name = 'Ece Kaya' WHERE Id = 1 AND Name = 'Toprak Karataş';");
            migrationBuilder.Sql("UPDATE Veterinarians SET Name = 'Deniz Arslan' WHERE Id = 2 AND Name = 'Adnan Karadağ';");
        }
    }
}
