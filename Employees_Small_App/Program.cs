
using System.Text.Json; // for JSON serialization/deserialization

namespace Employees_Small_App;

using System.Collections.Generic;
// 2. Main Application

class Program
{
    static void CountEmployeesByDepartment()
    {
        Dictionary<string, int> departmentCounts = new Dictionary<string, int>();

        foreach (Employee emp in employees)
        {
            if (departmentCounts.ContainsKey(emp.Department))
            {
                departmentCounts[emp.Department]++;
            }
            else
            {
                departmentCounts[emp.Department] = 1;
            }
        }

        foreach (var department in departmentCounts)
        {
            Console.WriteLine($"{department.Key}: {department.Value} employees");
        }
    }

    static List<Employee> employees = new List<Employee>();
    static int nextId = 1;
    static readonly string FilePath = "employees.json";

    static void Main()
    {
        LoadEmployees();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nEmployee Management System");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. List Employees");
            Console.WriteLine("3. Find Employee");
            Console.WriteLine("4. Update Employee");
            Console.WriteLine("5. Delete Employee");
            Console.WriteLine("6. Count Employees By Department");
            Console.WriteLine("7. Exit");
             // NEW

            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1": AddEmployee(); break;
                case "2": ListEmployees(); break;
                case "3": FindEmployee(); break;
                case "4": UpdateEmployee(); break;
                case "5": DeleteEmployee(); break;
                case "6": CountEmployeesByDepartment(); break;
                case "7": running = false; break;
                 // NEW
                default: Console.WriteLine("Invalid option. Please Try Again."); break;
            }
        }
    }

    static void SaveEmployees()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(employees, options);
        File.WriteAllText(FilePath, json);
    }

    static void LoadEmployees()
    {
        if (!File.Exists(FilePath)) return;

        try
        {
            string json = File.ReadAllText(FilePath);
            employees = JsonSerializer.Deserialize<List<Employee>>(json) ?? new List<Employee>();

            // LINQ in action: Find the highest ID so new employees don't get duplicate IDs
            if (employees.Any())
            {
                nextId = employees.Max(e => e.id) + 1;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not load saved data ({ex.Message}). Starting fresh.");
            employees = new List<Employee>();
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
        SaveEmployees();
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
            : employees.Where(e =>
                e.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.Email.Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList();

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

        SaveEmployees();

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
        SaveEmployees();

        Console.WriteLine("Employee deleted successfully.");
    }
}
