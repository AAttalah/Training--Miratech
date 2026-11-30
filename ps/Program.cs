using System;
using System.Collections.Generic;
using System.Linq;

namespace Employees_Small_App
{
    // 1. Defining The Employees Model
    public class Employee
    {
        public int id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public override string ToString() => $"ID: {id}, Name: {Name}, Dept: {Department}";
    }

    // 2. Main Application
    class Program
    {
        static List<Employee> employees = new List<Employee>();
        static int nextId = 1;

        static void Main()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nEmployee Management System");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. List Employees");
                Console.WriteLine("3. Find Employee");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine())
                {
                    case "1": AddEmployee(); break;
                    case "2": ListEmployees(); break;
                    case "3": FindEmployee(); break;
                    case "4": UpdateEmployee(); break;
                    case "5": DeleteEmployee(); break;
                    case "6": running = false; break;
                    default: Console.WriteLine("Invalid option. Please Try Again."); break;
                }
            }
        }

        static void AddEmployee()
        {
            Console.Write("Enter Name: ");
            string name = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            Console.Write("Enter Department: ");
            string department = (Console.ReadLine() ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(department))
            {
                Console.WriteLine("Department cannot be empty.");
                return;
            }

            var emp = new Employee
            {
                id = nextId++,
                Name = name,
                Department = department
            };

            employees.Add(emp);
            Console.WriteLine("Employee Added Successfully!");
        }

        static void ListEmployees()
        {
            Console.WriteLine("\n--- All Employees ---");
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                return;
            }

            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
            }
        }

        static void FindEmployee()
        {
            Console.Write("Enter Employee ID or Name to search: ");
            string query = (Console.ReadLine() ?? string.Empty).Trim();

            var results = int.TryParse(query, out int id)
                ? employees.Where(e => e.id == id).ToList()
                : employees.Where(e => e.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No matching employees found.");
                return;
            }

            Console.WriteLine("\n--- Search Results ---");
            results.ForEach(Console.WriteLine);
        }

        static void UpdateEmployee()
        {
            Console.Write("Enter Employee ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            var emp = employees.FirstOrDefault(e => e.id == id);
            if (emp == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            Console.WriteLine($"Current: {emp}");

            Console.Write("Enter new Name (press Enter to Keep Current): ");
            string? newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                emp.Name = newName.Trim();
            }

            Console.Write("Enter new Department (press Enter to Keep Current): ");
            string? newDept = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDept))
            {
                emp.Department = newDept.Trim();
            }

            Console.WriteLine($"Updated: {emp}");
        }

        static void DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }

            var emp = employees.FirstOrDefault(e => e.id == id);
            if (emp == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            employees.Remove(emp);
            Console.WriteLine("Employee deleted successfully.");
        }
    }
}
