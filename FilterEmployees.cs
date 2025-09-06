using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace PusulaCaseSolutions
{
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public System.DateTime HireDate { get; set; }
    }
    public static class FilterEmployees
    {
        public static string FilterEmployeesMethod(IEnumerable<Employee> employees)
        {
            if (employees == null)
            {
                return JsonSerializer.Serialize(new
                {
                    Names = Array.Empty<string>(),
                    TotalSalary = 0m,
                    AverageSalary = 0m,
                    MinSalary = 0m,
                    MaxSalary = 0m,
                    Count = 0
                });
            }

            var cutoff = new DateTime(2017, 12, 31);

            var filtered = employees
                .Where(e => e.Age >= 25 && e.Age <= 40)
                .Where(e => string.Equals(e.Department, "IT", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(e.Department, "Finance", StringComparison.OrdinalIgnoreCase))
                .Where(e => e.Salary >= 5000m && e.Salary <= 9000m)
                .Where(e => e.HireDate >= cutoff)
                .ToList();

            var names = filtered
                .Select(e => e.Name)
                .Where(n => !string.IsNullOrEmpty(n))
                .OrderByDescending(n => n.Length)
                .ThenBy(n => n)
                .ToList();

            decimal total = filtered.Sum(e => e.Salary);
            int count = filtered.Count;
            decimal avg = count > 0 ? Math.Round(total / count, 2, MidpointRounding.AwayFromZero) : 0m;
            decimal min = count > 0 ? filtered.Min(e => e.Salary) : 0m;
            decimal max = count > 0 ? filtered.Max(e => e.Salary) : 0m;

            var payload = new
            {
                Names = names,
                TotalSalary = total,
                AverageSalary = avg,
                MinSalary = min,
                MaxSalary = max,
                Count = count
            };

            return JsonSerializer.Serialize(payload);
        }
    }
}

