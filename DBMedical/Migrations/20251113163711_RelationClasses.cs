using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DBMedical.Migrations
{
    /// <inheritdoc />
    public partial class RelationClasses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Assignments",
                columns: table => new
                {
                    AssignmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuestID = table.Column<int>(type: "int", nullable: false),
                    ProcedureID = table.Column<int>(type: "int", nullable: false),
                    DoctorID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeSlot = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignments", x => x.AssignmentID);
                    table.ForeignKey(
                        name: "FK_Assignments_Guests_GuestID",
                        column: x => x.GuestID,
                        principalTable: "Guests",
                        principalColumn: "GuestID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Assignments_Procedures_ProcedureID",
                        column: x => x.ProcedureID,
                        principalTable: "Procedures",
                        principalColumn: "ProcedureID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Assignments_Staff_DoctorID",
                        column: x => x.DoctorID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Incidents",
                columns: table => new
                {
                    IncidentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    Resolved = table.Column<bool>(type: "bit", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.IncidentID);
                    table.ForeignKey(
                        name: "FK_Incidents_Staff_StaffID",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stays",
                columns: table => new
                {
                    StayID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuestID = table.Column<int>(type: "int", nullable: false),
                    RoomID = table.Column<int>(type: "int", nullable: false),
                    MealPlanID = table.Column<int>(type: "int", nullable: true),
                    DoctorID = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualCheckOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stays", x => x.StayID);
                    table.ForeignKey(
                        name: "FK_Stays_Guests_GuestID",
                        column: x => x.GuestID,
                        principalTable: "Guests",
                        principalColumn: "GuestID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stays_MealPlans_MealPlanID",
                        column: x => x.MealPlanID,
                        principalTable: "MealPlans",
                        principalColumn: "MealPlanID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Stays_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stays_Staff_DoctorID",
                        column: x => x.DoctorID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "AssignmentID", "Comments", "Date", "DoctorID", "GuestID", "ProcedureID", "Status", "TimeSlot" },
                values: new object[,]
                {
                    { 1, "Перше призначення", new DateTime(2025, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "Scheduled", "09:00-10:00" },
                    { 2, "Перше призначення", new DateTime(2025, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, "Scheduled", "11:00-12:00" }
                });

            migrationBuilder.InsertData(
                table: "Incidents",
                columns: new[] { "IncidentID", "Comment", "Date", "Description", "Resolved", "StaffID", "Type" },
                values: new object[,]
                {
                    { 1, "Потрібне втручання адміністрації", new DateTime(2025, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Скарга гостя", false, 1, "Complaint" },
                    { 2, "Чекаємо на ремонт", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Поломка обладнання", false, 2, "Technical" }
                });

            migrationBuilder.InsertData(
                table: "Stays",
                columns: new[] { "StayID", "ActualCheckOut", "CheckInDate", "CheckOutDate", "DoctorID", "GuestID", "MealPlanID", "PaymentStatus", "RoomID" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "Paid", 1 },
                    { 2, null, new DateTime(2025, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, "Pending", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_DoctorID",
                table: "Assignments",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_GuestID",
                table: "Assignments",
                column: "GuestID");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ProcedureID",
                table: "Assignments",
                column: "ProcedureID");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_StaffID",
                table: "Incidents",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_DoctorID",
                table: "Stays",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_GuestID",
                table: "Stays",
                column: "GuestID");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_MealPlanID",
                table: "Stays",
                column: "MealPlanID");

            migrationBuilder.CreateIndex(
                name: "IX_Stays_RoomID",
                table: "Stays",
                column: "RoomID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Assignments");

            migrationBuilder.DropTable(
                name: "Incidents");

            migrationBuilder.DropTable(
                name: "Stays");
        }
    }
}
