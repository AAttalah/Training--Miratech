# Employee Management System (`Employees_Small_App`)

A lightweight C# console application for managing employee records with built-in input validation and automatic JSON file persistence.

---

## Features

* **Full CRUD Operations:**
  * **Add Employee:** Create new records with auto-incrementing IDs.
  * **List Employees:** Display all stored employees in the console.
  * **Find Employee:** Search by exact **ID** or partial, case-insensitive **Name** and **Email**.
  * **Update Employee:** Modify an existing employee's details by ID—press **Enter** on any field to keep its current value.
  * **Delete Employee:** Remove an employee record by ID.
* **Department Analytics:** Count and display the total number of employees grouped by department.
* **Input Validation & Normalization:**
  * Enforces non-empty names and automatically trims extra whitespace.
  * Validates email format (`name@company.com`).
  * Restricts departments to an allowed whitelist (**IT**, **HR**, **Sales**, **Finance**) and normalizes casing automatically.
  * Loops in place on invalid entries with clear error messages instead of crashing or returning to the main menu.
* **Persistent JSON Storage:** Automatically loads existing records from `employees.json` on startup and saves every change immediately.

---

## Project Structure

```text
Employees_Small_App/
├── Employees_Small_App.sln      # Visual Studio Solution file
├── Employees_Small_App.csproj   # Project configuration (.NET 10.0)
├── Program.cs                   # Main application loop, menu, and CRUD logic
├── Employee.cs                  # Employee data model
├── EmployeeRules.cs             # Validation and normalization rules
├── InputHelper.cs               # Reusable console input validation loop
└── employees.json               # Local JSON data store
```

---

## Prerequisites

* [.NET 10.0 SDK](https://microsoft.com) (or Visual Studio 2022/2026 with .NET desktop development workload)

---

## Getting Started

1. **Clone or download** the repository to your local machine.
2. Open a terminal in the project folder (where `Employees_Small_App.csproj` is located).
3. **Run the application:**
   ```bash
   dotnet run
   ```
   *(Alternatively, open `Employees_Small_App.sln` in Visual Studio and press **F5** or **Ctrl + F5**.)*

---

## Usage Example

```text
Employee Management System
1. Add Employee
2. List Employees
3. Find Employee
4. Update Employee
5. Delete Employee
6. Count Employees By Department
7. Exit
Select an option: 1
Enter Name: Sara
Enter Email: sara@company.com
Enter Department (IT, HR, Sales, Finance): it
Employee Added Successfully!
```
