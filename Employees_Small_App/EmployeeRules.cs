using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace Employees_Small_App
{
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

            // Fixed for compatibility with older .NET versions
            try
            {
                var mail = new MailAddress(trimmed);

                if (!mail.Host.Contains('.'))
                    return (false, string.Empty, "Invalid email format (example: name@company.com).");

                return (true, mail.Address, string.Empty);
            }
            catch (FormatException)
            {
                return (false, string.Empty, "Invalid email format (example: name@company.com).");
            }
        };

        public static readonly Func<string, (bool, string, string)> IsValidDepartment = input =>
        {
            string trimmed = input.Trim();

            if (string.IsNullOrWhiteSpace(trimmed))
                return (false, string.Empty, "Department cannot be empty.");

            if (!AllowedDepartments.Contains(trimmed))
                return (false, string.Empty, "Unknown department. Allowed: IT, HR, Sales, Finance.");

            string normalizedDept = AllowedDepartments.FirstOrDefault(
                d => d.Equals(trimmed, StringComparison.OrdinalIgnoreCase)) ?? trimmed;

            return (true, normalizedDept, string.Empty);
        };

        // Optional Name rule: allows pressing Enter (empty) during Update without failing validation, while still validating if text is typed.
        public static readonly Func<string, (bool, string, string)> IsValidOptionalName = input =>
            string.IsNullOrWhiteSpace(input) ? (true, string.Empty, string.Empty) : IsValidName(input);

        // Optional Email rule: allows keeping the existing email on Enter, or enforces valid email format if a new one is entered.
        public static readonly Func<string, (bool, string, string)> IsValidOptionalEmail = input =>
            string.IsNullOrWhiteSpace(input) ? (true, string.Empty, string.Empty) : IsValidEmail(input);

        // Optional Department rule: allows keeping the existing department on Enter, or checks AllowedDepartments if a new one is entered.
        public static readonly Func<string, (bool, string, string)> IsValidOptionalDepartment = input =>
            string.IsNullOrWhiteSpace(input) ? (true, string.Empty, string.Empty) : IsValidDepartment(input);
    }
}
