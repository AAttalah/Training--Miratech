using Employees_Small_App;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace Employees_Small_App
{
    // 3. Input Helper Class
    public static class InputHelper
    {
        public static T ReadValidInput<T>(
            string prompt,
            Func<string, (bool IsValid, T Value, string ErrorMessage)> validator)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;

                var result = validator(input);

                if (result.IsValid)
                {
                    return result.Value;
                }

                Console.WriteLine($"[ERROR] {result.ErrorMessage}\n");
            }
        }
    }
    // 4. Validators Class for each input 

    public static class EmployeeRules
    {
        private static readonly HashSet<string> AllowedDepartments =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "IT", "HR", "Sales", "Finance"
            };

        public static readonly Func<string, (bool, string, string)> IsValidName = input =>
        {
            if (string.IsNullOrWhiteSpace(input))
                return (false, string.Empty, "Name cannot be empty.");

            return (true, input.Trim(), string.Empty);
        };

        public static readonly Func<string, (bool, string, string)> IsValidEmail = input =>
        {
            string trimmed = input.Trim();

            if (string.IsNullOrWhiteSpace(trimmed))
                return (false, string.Empty, "Email cannot be empty.");

            if (!MailAddress.TryCreate(trimmed, out var mail) || !mail.Host.Contains('.'))
                return (false, string.Empty, "Invalid email format (example: name@company.com).");

            return (true, mail.Address, string.Empty);
        };

        public static readonly Func<string, (bool, string, string)> IsValidDepartment = input =>
        {
            string trimmed = input.Trim();

            if (string.IsNullOrWhiteSpace(trimmed))
                return (false, string.Empty, "Department cannot be empty.");

            if (!AllowedDepartments.Contains(trimmed))
                return (false, string.Empty, "Unknown department. Allowed: IT, HR, Sales, Finance.");

            AllowedDepartments.TryGetValue(trimmed, out string? normalizedDept);
            return (true, normalizedDept!, string.Empty);
        };
        //  Optional Name rule: allows pressing Enter (empty) during Update without failing validation, while still validating if text is typed.
        public static readonly Func<string, (bool, string, string)> IsValidOptionalName = input =>
            string.IsNullOrWhiteSpace(input) ? (true, string.Empty, string.Empty) : IsValidName(input);

        //  Optional Email rule: allows keeping the existing email on Enter, or enforces valid email format if a new one is entered.
        public static readonly Func<string, (bool, string, string)> IsValidOptionalEmail = input =>
            string.IsNullOrWhiteSpace(input) ? (true, string.Empty, string.Empty) : IsValidEmail(input);

        //  Optional Department rule: allows keeping the existing department on Enter, or checks AllowedDepartments if a new one is entered.
        public static readonly Func<string, (bool, string, string)> IsValidOptionalDepartment = input =>
            string.IsNullOrWhiteSpace(input) ? (true, string.Empty, string.Empty) : IsValidDepartment(input);
    }
}

// 1. Defining The Employees Model
public class Employee
{
    public int id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    public override string ToString() => $"ID: {id}, Name: {Name}, Email: {Email}, Dept: {Department}";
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
        // [EDIT 4 - REPLACED] Replaced manual Console.ReadLine + if-check with InputHelper + IsValidName so empty input retries in place instead of exiting to the menu.
        string name = InputHelper.ReadValidInput("Enter Name: ", EmployeeRules.IsValidName);

        // [EDIT 5 - ADDED] Added email prompt using InputHelper + IsValidEmail so every new employee gets a validated email address.
        string email = InputHelper.ReadValidInput("Enter Email: ", EmployeeRules.IsValidEmail);

        // [EDIT 6 - REPLACED] Replaced manual department check with InputHelper + IsValidDepartment to enforce the AllowedDepartments whitelist and normalize casing.
        string department = InputHelper.ReadValidInput(
            "Enter Department (IT, HR, Sales, Finance): ",
            EmployeeRules.IsValidDepartment);


        var emp = new Employee
        {
            id = nextId++,
            Name = name,
            Email = email,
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
        Console.Write("Enter Employee ID, Email, or Name to search: ");
        string query = (Console.ReadLine() ?? string.Empty).Trim();

        var results = int.TryParse(query, out int id)
            ? employees.Where(e => e.id == id).ToList()
            : employees.Where(e => e.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        // [EDIT 9 - ADDED] Added "|| e.Email.Contains(...)" so searches also match employee email addresses.
        e.Email.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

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

        // [EDIT 10 - REPLACED] Used InputHelper + IsValidOptionalName so whitespace-only input is trimmed cleanly while Enter keeps the old name.

        string newName = InputHelper.ReadValidInput(
           "Enter new Name (press Enter to Keep Current): ",
           EmployeeRules.IsValidOptionalName);
        // [EDIT 11 - MODIFIED] Only overwrites emp.Name if the user actually typed a new name.
        if (!string.IsNullOrEmpty(newName)) emp.Name = newName;

        // [EDIT 12 - ADDED] Added optional email update using IsValidOptionalEmail so users can update their email without saving a broken format.
        string newEmail = InputHelper.ReadValidInput(
               "Enter new Email (press Enter to Keep Current): ",
               EmployeeRules.IsValidOptionalEmail);
        // [EDIT 13 - ADDED] Updates emp.Email only when a new valid email was entered.
        if (!string.IsNullOrEmpty(newEmail)) emp.Email = newEmail;

        // [EDIT 14 - REPLACED] Replaced raw Console.ReadLine() with IsValidOptionalDepartment so users cannot bypass AllowedDepartments during an update.

        string newDept = InputHelper.ReadValidInput(
               "Enter new Department (IT, HR, Sales, Finance - press Enter to Keep Current): ",
               EmployeeRules.IsValidOptionalDepartment);

        // [EDIT 15 - MODIFIED] Updates emp.Department with the normalized department name only if entered.
        if (!string.IsNullOrEmpty(newDept)) emp.Department = newDept;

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
