using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DBMedical.Context;
using DBMedical.Models.Basical;
using DBMedical.Models.Medical;
using DBMedical.Models.Relations;


namespace MedicalApp.Tests
{
    class Program
    {

        static void Main(string[] args)
        {
            using var context = new DBMedicalContext();
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== LINQ: Вибірка з умовою ===");
            // 1. Вибірка гостей з певним обмеженням по їжі
            var guestsWithDiet = context.Guests
                .Where(g => g.FoodRestrictions.Contains("Вегетаріанська"))
                .ToList();
            guestsWithDiet.ForEach(g => Console.WriteLine($"{g.FirstName} {g.LastName} - {g.FoodRestrictions}"));

            // 2. Пошук конкретного гостя за паспортом
            var guestByPassport = context.Guests
                .FirstOrDefault(g => g.PassportNumber == "AB123456");
            Console.WriteLine($"\nГість за паспортом AB123456: {guestByPassport?.FirstName} {guestByPassport?.LastName}");

            // 3. Використання Find (за ключем)
            var guestById = context.Guests.Find(3);
            Console.WriteLine($"\nГість з ID 3: {guestById.FirstName} {guestById.LastName}");

            Console.WriteLine("\n=== LINQ: Include (зв'язки) ===");
            // Вибірка проживань з включенням гостя, кімнати та плану харчування
            var staysWithDetails = context.Stays
                .Include(s => s.Guest)
                .Include(s => s.Room)
                .Include(s => s.MealPlan)
                .ToList();

            foreach (var stay in staysWithDetails)
            {
                Console.WriteLine($"StayID: {stay.StayID}, Гість: {stay.Guest.FirstName} {stay.Guest.LastName}, " +
                                  $"Кімната: {stay.Room.RoomNumber}, План харчування: {stay.MealPlan.DietType}");
            }

            Console.WriteLine("\n=== LINQ: Сортування, підрахунок, агрегація ===");
            // 1. Сортування гостей за прізвищем
            var guestsSorted = context.Guests
                .OrderBy(g => g.LastName)
                .ToList();
            guestsSorted.ForEach(g => Console.WriteLine($"{g.LastName}, {g.FirstName}"));

            // 2. Підрахунок кількості гостей
            var guestCount = context.Guests.Count();
            Console.WriteLine($"\nКількість гостей: {guestCount}");

            // 3. Середній ліміт страхування
            var averageInsurance = context.Guests.Average(g => g.InsuranceLimit);
            Console.WriteLine($"\nСередній ліміт страхування: {averageInsurance}");

            // 4. Вибірка процедур, що потребують обладнання, і сортування за назвою
            var proceduresWithEquipment = context.Procedures
                .Where(p => p.EquipmentRequired)
                .OrderBy(p => p.ProcedureName)
                .ToList();
            Console.WriteLine("\nПроцедури, що потребують обладнання:");
            proceduresWithEquipment.ForEach(p => Console.WriteLine($"{p.ProcedureName} - {p.ProcedureType}"));

            // 5. Вибірка всіх призначень з включенням гостя та процедури
            var assignments = context.Assignments
                .Include(a => a.Guest)
                .Include(a => a.Procedure)
                .ToList();
            Console.WriteLine("\nПризначення:");
            assignments.ForEach(a =>
                Console.WriteLine($"Гість: {a.Guest.FirstName} {a.Guest.LastName}, " +
                                  $"Процедура: {a.Procedure.ProcedureName}, Дата: {a.Date.ToShortDateString()}"));
        }
    }
}
