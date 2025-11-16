using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DBMedical.Migrations
{
    /// <inheritdoc />
    public partial class MedicalFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LabTests",
                columns: table => new
                {
                    TestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuestID = table.Column<int>(type: "int", nullable: false),
                    TestType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateTaken = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResultDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DoctorID = table.Column<int>(type: "int", nullable: false),
                    ResultSummary = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabTests", x => x.TestID);
                    table.ForeignKey(
                        name: "FK_LabTests_Guests_GuestID",
                        column: x => x.GuestID,
                        principalTable: "Guests",
                        principalColumn: "GuestID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LabTests_Staff_DoctorID",
                        column: x => x.DoctorID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Procedures",
                columns: table => new
                {
                    ProcedureID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcedureName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TemperatureRange = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Contraindications = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EquipmentRequired = table.Column<bool>(type: "bit", nullable: false),
                    ProcedureType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedures", x => x.ProcedureID);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentPrograms",
                columns: table => new
                {
                    ProgramID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgramName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentPrograms", x => x.ProgramID);
                });

            migrationBuilder.InsertData(
                table: "LabTests",
                columns: new[] { "TestID", "DateTaken", "DoctorID", "GuestID", "ResultDate", "ResultSummary", "Status", "TestType" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, new DateTime(2025, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Без відхилень", "Готово", "Загальний аналіз крові" },
                    { 2, new DateTime(2025, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Норма", "Готово", "Аналіз сечі" }
                });

            migrationBuilder.InsertData(
                table: "Procedures",
                columns: new[] { "ProcedureID", "Contraindications", "DurationMinutes", "EquipmentRequired", "ProcedureName", "ProcedureType", "TemperatureRange" },
                values: new object[,]
                {
                    { 1, "Проблеми зі спиною", 40, true, "Масаж спини", "Масаж", "36-38°C" },
                    { 2, "Гіпертонія", 30, true, "Гідротерапія", "Водна", "34-37°C" }
                });

            migrationBuilder.InsertData(
                table: "TreatmentPrograms",
                columns: new[] { "ProgramID", "Description", "DurationDays", "ProgramName" },
                values: new object[,]
                {
                    { 1, "Зниження артеріального тиску", 10, "Кардіо-релакс" },
                    { 2, "Релаксаційна терапія", 7, "Антистрес" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabTests_DoctorID",
                table: "LabTests",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_LabTests_GuestID",
                table: "LabTests",
                column: "GuestID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LabTests");

            migrationBuilder.DropTable(
                name: "Procedures");

            migrationBuilder.DropTable(
                name: "TreatmentPrograms");
        }
    }
}
