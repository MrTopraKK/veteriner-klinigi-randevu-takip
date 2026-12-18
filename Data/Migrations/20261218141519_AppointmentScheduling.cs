using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinerKlinigi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AppointmentScheduling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OwnerId = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Species = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Breed = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    WeightKg = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pets_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Veterinarians",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinarians", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PetId = table.Column<int>(type: "INTEGER", nullable: false),
                    VeterinarianId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClinicServiceId = table.Column<int>(type: "INTEGER", nullable: true),
                    ServiceName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DurationMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                    FeeInKurus = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    StartsAt = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    EndsAt = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.CheckConstraint("CK_Appointments_Range", "StartsAt < EndsAt");
                    table.ForeignKey(
                        name: "FK_Appointments_ClinicServices_ClinicServiceId",
                        column: x => x.ClinicServiceId,
                        principalTable: "ClinicServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Appointments_Pets_PetId",
                        column: x => x.PetId,
                        principalTable: "Pets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Veterinarians_VeterinarianId",
                        column: x => x.VeterinarianId,
                        principalTable: "Veterinarians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VeterinarianHours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VeterinarianId = table.Column<int>(type: "INTEGER", nullable: false),
                    Day = table.Column<int>(type: "INTEGER", nullable: false),
                    StartsAt = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    EndsAt = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeterinarianHours", x => x.Id);
                    table.CheckConstraint("CK_VeterinarianHours_Range", "StartsAt < EndsAt");
                    table.ForeignKey(
                        name: "FK_VeterinarianHours_Veterinarians_VeterinarianId",
                        column: x => x.VeterinarianId,
                        principalTable: "Veterinarians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VeterinarianServices",
                columns: table => new
                {
                    VeterinarianId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClinicServiceId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeterinarianServices", x => new { x.VeterinarianId, x.ClinicServiceId });
                    table.ForeignKey(
                        name: "FK_VeterinarianServices_ClinicServices_ClinicServiceId",
                        column: x => x.ClinicServiceId,
                        principalTable: "ClinicServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VeterinarianServices_Veterinarians_VeterinarianId",
                        column: x => x.VeterinarianId,
                        principalTable: "Veterinarians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Veterinarians",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Ece Kaya" },
                    { 2, "Deniz Arslan" }
                });

            migrationBuilder.InsertData(
                table: "VeterinarianHours",
                columns: new[] { "Id", "Day", "EndsAt", "StartsAt", "VeterinarianId" },
                values: new object[,]
                {
                    { 1, 1, new TimeOnly(15, 30, 0), new TimeOnly(9, 30, 0), 1 },
                    { 2, 2, new TimeOnly(15, 30, 0), new TimeOnly(9, 30, 0), 1 },
                    { 3, 3, new TimeOnly(15, 30, 0), new TimeOnly(9, 30, 0), 1 },
                    { 4, 4, new TimeOnly(15, 30, 0), new TimeOnly(9, 30, 0), 1 },
                    { 5, 5, new TimeOnly(15, 30, 0), new TimeOnly(9, 30, 0), 1 },
                    { 6, 6, new TimeOnly(13, 30, 0), new TimeOnly(9, 30, 0), 1 },
                    { 7, 1, new TimeOnly(18, 0, 0), new TimeOnly(11, 0, 0), 2 },
                    { 8, 2, new TimeOnly(18, 0, 0), new TimeOnly(11, 0, 0), 2 },
                    { 9, 3, new TimeOnly(18, 0, 0), new TimeOnly(11, 0, 0), 2 },
                    { 10, 4, new TimeOnly(18, 0, 0), new TimeOnly(11, 0, 0), 2 },
                    { 11, 5, new TimeOnly(18, 0, 0), new TimeOnly(11, 0, 0), 2 },
                    { 12, 6, new TimeOnly(14, 0, 0), new TimeOnly(11, 0, 0), 2 }
                });

            migrationBuilder.InsertData(
                table: "VeterinarianServices",
                columns: new[] { "ClinicServiceId", "VeterinarianId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 1, 2 },
                    { 2, 2 },
                    { 3, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClinicServiceId",
                table: "Appointments",
                column: "ClinicServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PetId",
                table: "Appointments",
                column: "PetId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_VeterinarianId_Date_StartsAt",
                table: "Appointments",
                columns: new[] { "VeterinarianId", "Date", "StartsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Pets_OwnerId",
                table: "Pets",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_VeterinarianHours_VeterinarianId_Day_StartsAt",
                table: "VeterinarianHours",
                columns: new[] { "VeterinarianId", "Day", "StartsAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VeterinarianServices_ClinicServiceId",
                table: "VeterinarianServices",
                column: "ClinicServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "VeterinarianHours");

            migrationBuilder.DropTable(
                name: "VeterinarianServices");

            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropTable(
                name: "Veterinarians");
        }
    }
}
