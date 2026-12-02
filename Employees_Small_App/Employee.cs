namespace Employees_Small_App
{
    // 1. Defining The Employees Model
    public class Employee
    {
        public int id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public override string ToString() => $"ID: {id}, Name: {Name}, Email: {Email}, Dept: {Department}";
    }
}
