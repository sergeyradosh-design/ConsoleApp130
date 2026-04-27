using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

namespace EF_Search
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EmployeesDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "Ivan", Age = 25 },
                new Employee { Id = 2, Name = "Oleg", Age = 30 },
                new Employee { Id = 3, Name = "Anna", Age = 25 },
                new Employee { Id = 4, Name = "Maria", Age = 28 },
                new Employee { Id = 5, Name = "Igor", Age = 30 }
            );
        }
    }
    class Program
    {
        static void Main()
        {
            using (var db = new AppDbContext())
            {
                db.Database.Migrate(); 

                Console.WriteLine("=== ПОШУК СПІВРОБІТНИКІВ ===");
                Console.WriteLine("1 - Пошук за іменем");
                Console.WriteLine("2 - Пошук за віком");
                Console.Write("Ваш вибір: ");

                int choice = int.Parse(Console.ReadLine());

                List<Employee> result = new List<Employee>();

                if (choice == 1)
                {
                    Console.Write("Введіть частину імені: ");
                    string namePart = Console.ReadLine();

                    result = db.Employees
                        .Where(e => e.Name.Contains(namePart))
                        .ToList();
                }
                else if (choice == 2)
                {
                    Console.Write("Введіть вік: ");
                    int age = int.Parse(Console.ReadLine());

                    result = db.Employees
                        .Where(e => e.Age == age)
                        .ToList();
                }
                else
                {
                    Console.WriteLine("Невірний вибір!");
                    return;
                }
                if (result.Count == 0)
                {
                    Console.WriteLine("❌ Нічого не знайдено!");
                }
                else
                {
                    Console.WriteLine("\n✅ Результати пошуку:");
                    foreach (var emp in result)
                    {
                        Console.WriteLine($"{emp.Id}. {emp.Name}, {emp.Age} років");
                    }
                }
            }
        }
    }
}
