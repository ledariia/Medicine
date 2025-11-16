using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DBMedical.Migrations
{
    /// <inheritdoc />
    public partial class InitialBasical : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    EquipmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaintenanceDate = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.EquipmentID);
                });

            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    GuestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PassportNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: false),
                    FoodRestrictions = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HealthNotes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    InsuranceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsuranceLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.GuestID);
                });

            migrationBuilder.CreateTable(
                name: "MealPlans",
                columns: table => new
                {
                    MealPlanID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DietType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CaloriesPerDay = table.Column<int>(type: "int", nullable: false),
                    MealsPerDay = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPlans", x => x.MealPlanID);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    RoomID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Building = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RoomType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    CurrentCondition = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.RoomID);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    StaffID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Schedule = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Qualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.StaffID);
                });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "EquipmentID", "Location", "MaintenanceDate", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "Каб. 5", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "УЗД-апарат", "Справний" },
                    { 2, "Лаб. 2", new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Біохімічний аналізатор", "Потребує перевірки" }
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "GuestID", "DateOfBirth", "Email", "FirstName", "FoodRestrictions", "HealthNotes", "InsuranceLimit", "InsuranceType", "LastName", "MiddleName", "PassportNumber", "Phone" },
                values: new object[,]
                {
                    { 1, new DateTime(1985, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ivan@gmail.com", "Іван", null, null, 5000m, "Базова", "Іваненко", null, "AB123456", "0501234567" },
                    { 2, new DateTime(1990, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "olena@gmail.com", "Олена", null, null, 10000m, "Преміум", "Петренко", null, "CD987654", "0677654321" }
                });

            migrationBuilder.InsertData(
                table: "MealPlans",
                columns: new[] { "MealPlanID", "CaloriesPerDay", "DietType", "MealsPerDay", "Notes" },
                values: new object[,]
                {
                    { 1, 2200, "Збалансована", 3, "Без обмежень" },
                    { 2, 1800, "Дієтична", 4, "Без смаженого" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "RoomID", "Building", "Capacity", "CurrentCondition", "RoomNumber", "RoomType", "Status" },
                values: new object[,]
                {
                    { 1, "A", 1, "Чистий", "101", "Одномісний", "Вільний" },
                    { 2, "B", 2, "Потребує прибирання", "205", "Двомісний", "Зайнятий" }
                });

            migrationBuilder.InsertData(
                table: "Staff",
                columns: new[] { "StaffID", "Department", "FirstName", "LastName", "Position", "Qualification", "Schedule", "Status" },
                values: new object[,]
                {
                    { 1, "Терапія", "Марія", "Сидоренко", "Лікар", "Вища", null, "Активний" },
                    { 2, "Процедурна", "Петро", "Коваль", "Медсестра", "Середня", null, "Активний" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Equipment");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DropTable(
                name: "MealPlans");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Staff");
        }
    }
}
