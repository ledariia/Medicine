using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DBMedical.Migrations
{
    /// <inheritdoc />
    public partial class NewSeeds1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ProgramProcedures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ProcedureEquipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "EquipmentID", "Location", "MaintenanceDate", "Name", "Status" },
                values: new object[,]
                {
                    { 3, "Каб. 3", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Масажний стіл", "Справний" },
                    { 4, "Зал 1", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Йога-килим", "Справний" }
                });

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 1,
                columns: new[] { "FoodRestrictions", "HealthNotes", "MiddleName" },
                values: new object[] { "Без лактози", "Гіпертонія", "Іванович" });

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 2,
                columns: new[] { "FoodRestrictions", "HealthNotes", "MiddleName" },
                values: new object[] { "Вегетаріанська", "Астма", "Сергіївна" });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "GuestID", "DateOfBirth", "Email", "FirstName", "FoodRestrictions", "HealthNotes", "InsuranceLimit", "InsuranceType", "LastName", "MiddleName", "PassportNumber", "Phone" },
                values: new object[,]
                {
                    { 3, new DateTime(1978, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "andriy@gmail.com", "Андрій", "Без глютену", "Серцево-судинні проблеми", 7000m, "Стандарт", "Савченко", "Петрович", "EF456789", "0631234567" },
                    { 4, new DateTime(1982, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "maria@gmail.com", "Марія", "Без цукру", "Діабет", 12000m, "Преміум", "Коваленко", "Іванівна", "GH234567", "0987654321" },
                    { 5, new DateTime(1995, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "serg@gmail.com", "Сергій", "-", "-", 5000m, "Базова", "Ткаченко", "Андрійович", "IJ345678", "0661122334" }
                });

            migrationBuilder.InsertData(
                table: "MealPlans",
                columns: new[] { "MealPlanID", "CaloriesPerDay", "DietType", "MealsPerDay", "Notes" },
                values: new object[,]
                {
                    { 3, 2000, "Вегетаріанська", 3, "Виключно рослинна їжа" },
                    { 4, 2500, "Кето", 3, "Низько вуглеводна" }
                });

            migrationBuilder.InsertData(
                table: "ProcedureEquipments",
                columns: new[] { "EquipmentID", "ProcedureID", "Id" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "Procedures",
                columns: new[] { "ProcedureID", "Contraindications", "DurationMinutes", "EquipmentRequired", "ProcedureName", "ProcedureType", "TemperatureRange" },
                values: new object[,]
                {
                    { 3, "Алергія на ефірні масла", 20, false, "Ароматерапія", "Релакс", "-" },
                    { 4, "Травми кінцівок", 45, true, "Фізіотерапія", "Терапевтична", "36-38°C" },
                    { 5, "Проблеми з серцем", 60, false, "Йога-сесія", "Фітнес", "-" }
                });

            migrationBuilder.InsertData(
                table: "ProgramProcedures",
                columns: new[] { "ProcedureID", "ProgramID", "Id" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 2, 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "RoomID", "Building", "Capacity", "CurrentCondition", "RoomNumber", "RoomType", "Status" },
                values: new object[,]
                {
                    { 3, "A", 2, "Чистий", "102", "Двомісний", "Вільний" },
                    { 4, "C", 4, "Чистий", "301", "Сімейний", "Вільний" },
                    { 5, "B", 1, "Чистий", "206", "Одномісний", "Зайнятий" }
                });

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 1,
                column: "Schedule",
                value: "Пн-Пт 08:00-16:00");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 2,
                column: "Schedule",
                value: "Пн-Сб 09:00-17:00");

            migrationBuilder.InsertData(
                table: "Staff",
                columns: new[] { "StaffID", "Department", "FirstName", "LastName", "Position", "Qualification", "Schedule", "Status" },
                values: new object[,]
                {
                    { 3, "Кардіо", "Ірина", "Гордієнко", "Лікар", "Вища", "Вт-Сб 10:00-18:00", "Активний" },
                    { 4, "Процедурна", "Олександр", "Бондаренко", "Масажист", "Середня", "Пн-Пт 08:00-16:00", "Активний" },
                    { 5, "Кардіо", "Людмила", "Дмитренко", "Лікар", "Вища", "Пн-Ср 09:00-17:00", "Активний" }
                });

            migrationBuilder.InsertData(
                table: "TreatmentPrograms",
                columns: new[] { "ProgramID", "Description", "DurationDays", "ProgramName" },
                values: new object[,]
                {
                    { 3, "Гідротерапія та релаксація", 5, "Водна терапія" },
                    { 4, "Очищення організму", 14, "Детокс-програма" }
                });

            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "AssignmentID", "Comments", "Date", "DoctorID", "GuestID", "ProcedureID", "Status", "TimeSlot" },
                values: new object[,]
                {
                    { 3, "Релаксаційна терапія", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 3, "Scheduled", "10:00-11:00" },
                    { 4, "Фізіотерапія після травми", new DateTime(2025, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, 4, "Scheduled", "14:00-15:00" },
                    { 5, "Йога-сесія для розслаблення", new DateTime(2025, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, 5, "Scheduled", "16:00-17:00" }
                });

            migrationBuilder.InsertData(
                table: "Incidents",
                columns: new[] { "IncidentID", "Comment", "Date", "Description", "Resolved", "StaffID", "Type" },
                values: new object[,]
                {
                    { 3, "Виправлено розкладом", new DateTime(2025, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Запізнення на процедуру", true, 3, "StaffIssue" },
                    { 4, "Закупівля запланована", new DateTime(2025, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Недостатня кількість інвентарю", false, 4, "Technical" },
                    { 5, "Вирішено", new DateTime(2025, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Скарга на температуру в кімнаті", true, 5, "Complaint" }
                });

            migrationBuilder.InsertData(
                table: "LabTests",
                columns: new[] { "TestID", "DateTaken", "DoctorID", "GuestID", "ResultDate", "ResultSummary", "Status", "TestType" },
                values: new object[,]
                {
                    { 3, new DateTime(2025, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Показники в нормі", "Готово", "Біохімічний аналіз крові" },
                    { 4, new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, new DateTime(2025, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Має підвищені значення", "Готово", "Аналіз на цукор" },
                    { 5, new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, new DateTime(2025, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Норма", "Готово", "Загальний аналіз крові" }
                });

            migrationBuilder.InsertData(
                table: "Stays",
                columns: new[] { "StayID", "ActualCheckOut", "CheckInDate", "CheckOutDate", "DoctorID", "GuestID", "MealPlanID", "PaymentStatus", "RoomID" },
                values: new object[,]
                {
                    { 3, null, new DateTime(2025, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 3, "Paid", 3 },
                    { 4, null, new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, 4, "Paid", 4 },
                    { 5, null, new DateTime(2025, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, 1, "Pending", 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "AssignmentID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "AssignmentID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "AssignmentID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "EquipmentID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "EquipmentID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "IncidentID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "IncidentID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "IncidentID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "TestID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "TestID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LabTests",
                keyColumn: "TestID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ProcedureEquipments",
                keyColumns: new[] { "EquipmentID", "ProcedureID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "ProcedureEquipments",
                keyColumns: new[] { "EquipmentID", "ProcedureID" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "ProgramProcedures",
                keyColumns: new[] { "ProcedureID", "ProgramID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "ProgramProcedures",
                keyColumns: new[] { "ProcedureID", "ProgramID" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "ProgramProcedures",
                keyColumns: new[] { "ProcedureID", "ProgramID" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Stays",
                keyColumn: "StayID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Stays",
                keyColumn: "StayID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Stays",
                keyColumn: "StayID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TreatmentPrograms",
                keyColumn: "ProgramID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TreatmentPrograms",
                keyColumn: "ProgramID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MealPlans",
                keyColumn: "MealPlanID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MealPlans",
                keyColumn: "MealPlanID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Procedures",
                keyColumn: "ProcedureID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Procedures",
                keyColumn: "ProcedureID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Procedures",
                keyColumn: "ProcedureID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "RoomID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "RoomID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "RoomID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ProgramProcedures");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ProcedureEquipments");

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 1,
                columns: new[] { "FoodRestrictions", "HealthNotes", "MiddleName" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "GuestID",
                keyValue: 2,
                columns: new[] { "FoodRestrictions", "HealthNotes", "MiddleName" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 1,
                column: "Schedule",
                value: null);

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffID",
                keyValue: 2,
                column: "Schedule",
                value: null);
        }
    }
}
