using DBMedical.Models.Basical;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;
using DBMedical.Models.Medical;
using DBMedical.Models.Relations;
using DBMedical.Models.Junctions;

namespace DBMedical.Context
{
    public class DBMedicalContext : DbContext
    {

        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<MealPlan> MealPlans { get; set; }
        public DbSet<Equipment> Equipment { get; set; }

        public DbSet<TreatmentProgram> TreatmentPrograms { get; set; }
        public DbSet<Procedure> Procedures { get; set; }
        public DbSet<LabTest> LabTests { get; set; }
        public DbSet<Stay> Stays { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<ProgramProcedure> ProgramProcedures { get; set; }
        public DbSet<ProcedureEquipment> ProcedureEquipments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("Server=.; Database=DbDemo; Integrated Security=True; Encrypt=True; TrustServerCertificate=True")
                .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Guest>()
            .Property(g => g.PassportNumber)
            .HasMaxLength(20);

            modelBuilder.Entity<Room>()
                .Property(r => r.RoomNumber)
                .HasMaxLength(10);

            modelBuilder.Entity<Staff>()
                .Property(s => s.Position)
                .HasMaxLength(50);

            modelBuilder.Entity<MealPlan>()
                .Property(m => m.DietType)
                .HasMaxLength(50);

            modelBuilder.Entity<Equipment>()
                .Property(e => e.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<Stay>()
                .HasOne(s => s.Guest)
                .WithMany(g => g.Stays)
                .HasForeignKey(s => s.GuestID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Stay>()
                .HasOne(s => s.Room)
                .WithMany(r => r.Stays)
                .HasForeignKey(s => s.RoomID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Stay>()
                .HasOne(s => s.MealPlan)
                .WithMany(m => m.Stays)
                .HasForeignKey(s => s.MealPlanID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Stay>()
                .HasOne(s => s.Doctor)
                .WithMany(st => st.Stays)
                .HasForeignKey(s => s.DoctorID)
                .OnDelete(DeleteBehavior.Restrict);

            // Assignment
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Guest)
                .WithMany(g => g.Assignments)
                .HasForeignKey(a => a.GuestID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Procedure)
                .WithMany(p => p.Assignments)
                .HasForeignKey(a => a.ProcedureID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Doctor)
                .WithMany(st => st.Assignments)
                .HasForeignKey(a => a.DoctorID)
                .OnDelete(DeleteBehavior.Restrict);

            // Incident
            modelBuilder.Entity<Incident>()
                .HasOne(i => i.Staff)
                .WithMany(st => st.Incidents)
                .HasForeignKey(i => i.StaffID)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Зв’язки ---
            // M–M: TreatmentProgram ↔ Procedure
            modelBuilder.Entity<ProgramProcedure>()
                .HasKey(pp => new { pp.ProgramID, pp.ProcedureID });

            modelBuilder.Entity<ProgramProcedure>()
                .HasOne(pp => pp.TreatmentProgram)
                .WithMany(tp => tp.ProgramProcedures)
                .HasForeignKey(pp => pp.ProgramID);

            modelBuilder.Entity<ProgramProcedure>()
                .HasOne(pp => pp.Procedure)
                .WithMany(p => p.ProgramProcedures)
                .HasForeignKey(pp => pp.ProcedureID);

            // M–M: Procedure ↔ Equipment
            modelBuilder.Entity<ProcedureEquipment>()
                .HasKey(pe => new { pe.ProcedureID, pe.EquipmentID });

            modelBuilder.Entity<ProcedureEquipment>()
                .HasOne(pe => pe.Procedure)
                .WithMany(p => p.ProcedureEquipments)
                .HasForeignKey(pe => pe.ProcedureID);

            modelBuilder.Entity<ProcedureEquipment>()
                .HasOne(pe => pe.Equipment)
                .WithMany(e => e.ProcedureEquipments)
                .HasForeignKey(pe => pe.EquipmentID);

            // N–1: LabTest → Guest
            modelBuilder.Entity<LabTest>()
                .HasOne(l => l.Guest)
                .WithMany(g => g.LabTests)
                .HasForeignKey(l => l.GuestID);

            // N–1: LabTest → Staff
            modelBuilder.Entity<LabTest>()
               .HasOne(l => l.Doctor)
               .WithMany(s => s.LabTests)
               .HasForeignKey(l => l.DoctorID);




            // --- ProcedureEquipment (M–M між Procedure і Equipment)
            modelBuilder.Entity<ProcedureEquipment>()
                  .HasKey(pe => new { pe.ProcedureID, pe.EquipmentID });

            modelBuilder.Entity<ProcedureEquipment>()
                .HasOne(pe => pe.Procedure)
                .WithMany(p => p.ProcedureEquipments)
                .HasForeignKey(pe => pe.ProcedureID);

            modelBuilder.Entity<ProcedureEquipment>()
                .HasOne(pe => pe.Equipment)
                .WithMany(e => e.ProcedureEquipments)
                .HasForeignKey(pe => pe.EquipmentID);
            // --- ProgramProcedure (M–M між Program і Procedure)
            modelBuilder.Entity<ProgramProcedure>()
               .HasKey(pp => new { pp.ProgramID, pp.ProcedureID });

            modelBuilder.Entity<ProgramProcedure>()
                .HasOne(pp => pp.TreatmentProgram)
                .WithMany(p => p.ProgramProcedures)
                .HasForeignKey(pp => pp.ProgramID);

            modelBuilder.Entity<ProgramProcedure>()
                .HasOne(pp => pp.Procedure)
                .WithMany(p => p.ProgramProcedures)
                .HasForeignKey(pp => pp.ProcedureID);
            modelBuilder.Entity<TreatmentProgram>()
               .Property(p => p.ProgramName)
               .HasMaxLength(100);

            modelBuilder.Entity<Procedure>()
                .Property(p => p.ProcedureName)
                .HasMaxLength(100);

            modelBuilder.Entity<LabTest>()
                .Property(t => t.TestType)
                .HasMaxLength(100);
            modelBuilder.Entity<Guest>().HasData(
                 new Guest { GuestID = 1, LastName = "Іваненко", FirstName = "Іван", MiddleName = "Іванович", PassportNumber = "AB123456", Phone = "0501234567", Email = "ivan@gmail.com", DateOfBirth = new DateTime(1985, 5, 10), FoodRestrictions = "Без лактози", HealthNotes = "Гіпертонія", InsuranceType = "Базова", InsuranceLimit = 5000 },
                 new Guest { GuestID = 2, LastName = "Петренко", FirstName = "Олена", MiddleName = "Сергіївна", PassportNumber = "CD987654", Phone = "0677654321", Email = "olena@gmail.com", DateOfBirth = new DateTime(1990, 3, 22), FoodRestrictions = "Вегетаріанська", HealthNotes = "Астма", InsuranceType = "Преміум", InsuranceLimit = 10000 },
                 new Guest { GuestID = 3, LastName = "Савченко", FirstName = "Андрій", MiddleName = "Петрович", PassportNumber = "EF456789", Phone = "0631234567", Email = "andriy@gmail.com", DateOfBirth = new DateTime(1978, 7, 15), FoodRestrictions = "Без глютену", HealthNotes = "Серцево-судинні проблеми", InsuranceType = "Стандарт", InsuranceLimit = 7000 },
                 new Guest { GuestID = 4, LastName = "Коваленко", FirstName = "Марія", MiddleName = "Іванівна", PassportNumber = "GH234567", Phone = "0987654321", Email = "maria@gmail.com", DateOfBirth = new DateTime(1982, 11, 5), FoodRestrictions = "Без цукру", HealthNotes = "Діабет", InsuranceType = "Преміум", InsuranceLimit = 12000 },
                 new Guest { GuestID = 5, LastName = "Ткаченко", FirstName = "Сергій", MiddleName = "Андрійович", PassportNumber = "IJ345678", Phone = "0661122334", Email = "serg@gmail.com", DateOfBirth = new DateTime(1995, 1, 30), FoodRestrictions = "-", HealthNotes = "-", InsuranceType = "Базова", InsuranceLimit = 5000 }
            );

            modelBuilder.Entity<Room>().HasData(
               new Room { RoomID = 1, Building = "A", RoomNumber = "101", RoomType = "Одномісний", Status = "Вільний", Capacity = 1, CurrentCondition = "Чистий" },
               new Room { RoomID = 2, Building = "B", RoomNumber = "205", RoomType = "Двомісний", Status = "Зайнятий", Capacity = 2, CurrentCondition = "Потребує прибирання" },
               new Room { RoomID = 3, Building = "A", RoomNumber = "102", RoomType = "Двомісний", Status = "Вільний", Capacity = 2, CurrentCondition = "Чистий" },
               new Room { RoomID = 4, Building = "C", RoomNumber = "301", RoomType = "Сімейний", Status = "Вільний", Capacity = 4, CurrentCondition = "Чистий" },
               new Room { RoomID = 5, Building = "B", RoomNumber = "206", RoomType = "Одномісний", Status = "Зайнятий", Capacity = 1, CurrentCondition = "Чистий" }
            );

            modelBuilder.Entity<Staff>().HasData(
                new Staff { StaffID = 1, LastName = "Сидоренко", FirstName = "Марія", Position = "Лікар", Department = "Терапія", Schedule = "Пн-Пт 08:00-16:00", Qualification = "Вища", Status = "Активний" },
                new Staff { StaffID = 2, LastName = "Коваль", FirstName = "Петро", Position = "Медсестра", Department = "Процедурна", Schedule = "Пн-Сб 09:00-17:00", Qualification = "Середня", Status = "Активний" },
                new Staff { StaffID = 3, LastName = "Гордієнко", FirstName = "Ірина", Position = "Лікар", Department = "Кардіо", Schedule = "Вт-Сб 10:00-18:00", Qualification = "Вища", Status = "Активний" },
                new Staff { StaffID = 4, LastName = "Бондаренко", FirstName = "Олександр", Position = "Масажист", Department = "Процедурна", Schedule = "Пн-Пт 08:00-16:00", Qualification = "Середня", Status = "Активний" },
                new Staff { StaffID = 5, LastName = "Дмитренко", FirstName = "Людмила", Position = "Лікар", Department = "Кардіо", Schedule = "Пн-Ср 09:00-17:00", Qualification = "Вища", Status = "Активний" }
            );

            modelBuilder.Entity<MealPlan>().HasData(
                new MealPlan { MealPlanID = 1, DietType = "Збалансована", CaloriesPerDay = 2200, MealsPerDay = 3, Notes = "Без обмежень" },
                new MealPlan { MealPlanID = 2, DietType = "Дієтична", CaloriesPerDay = 1800, MealsPerDay = 4, Notes = "Без смаженого" },
                new MealPlan { MealPlanID = 3, DietType = "Вегетаріанська", CaloriesPerDay = 2000, MealsPerDay = 3, Notes = "Виключно рослинна їжа" },
                new MealPlan { MealPlanID = 4, DietType = "Кето", CaloriesPerDay = 2500, MealsPerDay = 3, Notes = "Низько вуглеводна" }
            );

            modelBuilder.Entity<Equipment>().HasData(
                new Equipment { EquipmentID = 1, Name = "УЗД-апарат", Location = "Каб. 5", Status = "Справний", MaintenanceDate = new DateTime(2025, 1, 10) },
                new Equipment { EquipmentID = 2, Name = "Біохімічний аналізатор", Location = "Лаб. 2", Status = "Потребує перевірки", MaintenanceDate = new DateTime(2024, 12, 1) },
                new Equipment { EquipmentID = 3, Name = "Масажний стіл", Location = "Каб. 3", Status = "Справний", MaintenanceDate = new DateTime(2025, 3, 15) },
                new Equipment { EquipmentID = 4, Name = "Йога-килим", Location = "Зал 1", Status = "Справний", MaintenanceDate = new DateTime(2025, 2, 1) }
            );
            // ------------------ Medical ------------------


            modelBuilder.Entity<LabTest>().HasData(
                new LabTest { TestID = 1, GuestID = 1, TestType = "Загальний аналіз крові", DateTaken = new DateTime(2025, 5, 2), ResultDate = new DateTime(2025, 5, 4), Status = "Готово", DoctorID = 1, ResultSummary = "Без відхилень" },
                new LabTest { TestID = 2, GuestID = 2, TestType = "Аналіз сечі", DateTaken = new DateTime(2025, 5, 3), ResultDate = new DateTime(2025, 5, 5), Status = "Готово", DoctorID = 2, ResultSummary = "Норма" },
                new LabTest { TestID = 3, GuestID = 3, TestType = "Біохімічний аналіз крові", DateTaken = new DateTime(2025, 5, 4), ResultDate = new DateTime(2025, 5, 6), Status = "Готово", DoctorID = 3, ResultSummary = "Показники в нормі" },
                new LabTest { TestID = 4, GuestID = 4, TestType = "Аналіз на цукор", DateTaken = new DateTime(2025, 5, 5), ResultDate = new DateTime(2025, 5, 7), Status = "Готово", DoctorID = 4, ResultSummary = "Має підвищені значення" },
                new LabTest { TestID = 5, GuestID = 5, TestType = "Загальний аналіз крові", DateTaken = new DateTime(2025, 5, 6), ResultDate = new DateTime(2025, 5, 8), Status = "Готово", DoctorID = 5, ResultSummary = "Норма" }
            );
            modelBuilder.Entity<TreatmentProgram>().HasData(
                new TreatmentProgram { ProgramID = 1, ProgramName = "Кардіо-релакс", Description = "Зниження артеріального тиску", DurationDays = 10 },
                new TreatmentProgram { ProgramID = 2, ProgramName = "Антистрес", Description = "Релаксаційна терапія", DurationDays = 7 },
                new TreatmentProgram { ProgramID = 3, ProgramName = "Водна терапія", Description = "Гідротерапія та релаксація", DurationDays = 5 },
                new TreatmentProgram { ProgramID = 4, ProgramName = "Детокс-програма", Description = "Очищення організму", DurationDays = 14 }
            );

            // --- Procedures ---
            modelBuilder.Entity<Procedure>().HasData(
                new Procedure { ProcedureID = 1, ProcedureName = "Масаж спини", TemperatureRange = "36-38°C", DurationMinutes = 40, Contraindications = "Проблеми зі спиною", EquipmentRequired = true, ProcedureType = "Масаж" },
                new Procedure { ProcedureID = 2, ProcedureName = "Гідротерапія", TemperatureRange = "34-37°C", DurationMinutes = 30, Contraindications = "Гіпертонія", EquipmentRequired = true, ProcedureType = "Водна" },
                new Procedure { ProcedureID = 3, ProcedureName = "Ароматерапія", TemperatureRange = "-", DurationMinutes = 20, Contraindications = "Алергія на ефірні масла", EquipmentRequired = false, ProcedureType = "Релакс" },
                new Procedure { ProcedureID = 4, ProcedureName = "Фізіотерапія", TemperatureRange = "36-38°C", DurationMinutes = 45, Contraindications = "Травми кінцівок", EquipmentRequired = true, ProcedureType = "Терапевтична" },
                new Procedure { ProcedureID = 5, ProcedureName = "Йога-сесія", TemperatureRange = "-", DurationMinutes = 60, Contraindications = "Проблеми з серцем", EquipmentRequired = false, ProcedureType = "Фітнес" }
            );
            // ==== Seed папки Relations ====
            modelBuilder.Entity<Stay>().HasData(
                new Stay { StayID = 1, GuestID = 1, RoomID = 1, MealPlanID = 1, DoctorID = 1, CheckInDate = new DateTime(2025, 11, 1), CheckOutDate = new DateTime(2025, 11, 10), ActualCheckOut = null, PaymentStatus = "Paid" },
                new Stay { StayID = 2, GuestID = 2, RoomID = 2, MealPlanID = 2, DoctorID = 2, CheckInDate = new DateTime(2025, 11, 3), CheckOutDate = new DateTime(2025, 11, 12), ActualCheckOut = null, PaymentStatus = "Pending" },
                new Stay { StayID = 3, GuestID = 3, RoomID = 3, MealPlanID = 3, DoctorID = 3, CheckInDate = new DateTime(2025, 11, 5), CheckOutDate = new DateTime(2025, 11, 15), ActualCheckOut = null, PaymentStatus = "Paid" },
                new Stay { StayID = 4, GuestID = 4, RoomID = 4, MealPlanID = 4, DoctorID = 4, CheckInDate = new DateTime(2025, 11, 6), CheckOutDate = new DateTime(2025, 11, 16), ActualCheckOut = null, PaymentStatus = "Paid" },
                new Stay { StayID = 5, GuestID = 5, RoomID = 5, MealPlanID = 1, DoctorID = 5, CheckInDate = new DateTime(2025, 11, 7), CheckOutDate = new DateTime(2025, 11, 17), ActualCheckOut = null, PaymentStatus = "Pending" }
            );

            modelBuilder.Entity<Assignment>().HasData(
                new Assignment { AssignmentID = 1, GuestID = 1, ProcedureID = 1, DoctorID = 1, Date = new DateTime(2025, 11, 2), TimeSlot = "09:00-10:00", Status = "Scheduled", Comments = "Перше призначення" },
                new Assignment { AssignmentID = 2, GuestID = 2, ProcedureID = 2, DoctorID = 2, Date = new DateTime(2025, 11, 4), TimeSlot = "11:00-12:00", Status = "Scheduled", Comments = "Перше призначення" },
                new Assignment { AssignmentID = 3, GuestID = 3, ProcedureID = 3, DoctorID = 3, Date = new DateTime(2025, 11, 6), TimeSlot = "10:00-11:00", Status = "Scheduled", Comments = "Релаксаційна терапія" },
                new Assignment { AssignmentID = 4, GuestID = 4, ProcedureID = 4, DoctorID = 4, Date = new DateTime(2025, 11, 8), TimeSlot = "14:00-15:00", Status = "Scheduled", Comments = "Фізіотерапія після травми" },
                new Assignment { AssignmentID = 5, GuestID = 5, ProcedureID = 5, DoctorID = 5, Date = new DateTime(2025, 11, 10), TimeSlot = "16:00-17:00", Status = "Scheduled", Comments = "Йога-сесія для розслаблення" }
            );

            modelBuilder.Entity<Incident>().HasData(
               new Incident { IncidentID = 1, StaffID = 1, Date = new DateTime(2025, 11, 5), Description = "Скарга гостя", Type = "Complaint", Resolved = false, Comment = "Потрібне втручання адміністрації" },
               new Incident { IncidentID = 2, StaffID = 2, Date = new DateTime(2025, 11, 6), Description = "Поломка обладнання", Type = "Technical", Resolved = false, Comment = "Чекаємо на ремонт" },
               new Incident { IncidentID = 3, StaffID = 3, Date = new DateTime(2025, 11, 7), Description = "Запізнення на процедуру", Type = "StaffIssue", Resolved = true, Comment = "Виправлено розкладом" },
               new Incident { IncidentID = 4, StaffID = 4, Date = new DateTime(2025, 11, 8), Description = "Недостатня кількість інвентарю", Type = "Technical", Resolved = false, Comment = "Закупівля запланована" },
               new Incident { IncidentID = 5, StaffID = 5, Date = new DateTime(2025, 11, 9), Description = "Скарга на температуру в кімнаті", Type = "Complaint", Resolved = true, Comment = "Вирішено" }

            );

            modelBuilder.Entity<ProgramProcedure>().HasData(
    new { ProgramID = 1, ProcedureID = 1 },
    new { ProgramID = 1, ProcedureID = 2 },
    new { ProgramID = 2, ProcedureID = 2 }
);

            modelBuilder.Entity<ProcedureEquipment>().HasData(
                new { ProcedureID = 1, EquipmentID = 1 },
                new { ProcedureID = 2, EquipmentID = 2 }
            );




        }
    }
}

