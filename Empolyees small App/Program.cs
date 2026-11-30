namespace Empolyees_small_App
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    // 1. Define the Employee model
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public override string ToString() => $"ID: {Id} | Name: {Name} | Dept: {Department}";
    }

    // 2. Main Application Loop
    class Program
    {
        // In-memory storage
        static List<Employee> employees = new List<Employee>();
        static int nextId = 1;

        static void Main()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Manage Employee ---");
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
                    default: Console.WriteLine("Invalid option. Try again."); break;
                }
            }
        }

        static void AddEmployee()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "Unknown";

            Console.Write("Enter Department: ");
            string dept = Console.ReadLine() ?? "General";

            var emp = new Employee
            {
                Id = nextId++,
                Name = name,
                Department = dept
            };

            employees.Add(emp);
            Console.WriteLine($"Added: {emp}");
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
            string query = Console.ReadLine() ?? "";

            // Search by ID if numeric, otherwise partial case-insensitive Name match
            var results = int.TryParse(query, out int id)
                ? employees.Where(e => e.Id == id).ToList()
                : employees.Where(e => e.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No matching employee found.");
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

            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                Console.WriteLine("Employee ID not found.");
                return;
            }

            Console.WriteLine($"Current: {emp}");

            Console.Write("Enter new Name (press Enter to keep current): ");
            string? newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                emp.Name = newName;
            }

            Console.Write("Enter new Department (press Enter to keep current): ");
            string? newDept = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDept))
            {
                emp.Department = newDept;
            }

            Console.WriteLine($"Updated: {emp}");
        }

        static void DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                // FirstOrDefault returns null if not found
                var emp = employees.FirstOrDefault(e => e.Id == id);
                if (emp != null)
                {
                    employees.Remove(emp);
                    Console.WriteLine($"Deleted employee: {emp.Name}");
                }
                else
                {
                    Console.WriteLine("Employee ID not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
        }
    }
}
