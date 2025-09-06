using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

namespace PusulaCaseSolutions
{
    public static class FilterPeopleFromXml
    {
        public static string FilterPeopleFromXmlMethod(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
            {
                return JsonSerializer.Serialize(new
                {
                    Names = Array.Empty<string>(),
                    TotalSalary = 0m,
                    AverageSalary = 0m,
                    MaxSalary = 0m,
                    Count = 0
                });
            }

            var doc = XDocument.Parse(xmlData);
            var cutoff = new DateTime(2019, 1, 1);

            var matches = doc.Descendants("Person")
                .Select(p => new
                {
                    Name = (string)p.Element("Name"),
                    Age = (int?)p.Element("Age") ?? 0,
                    Department = (string)p.Element("Department"),
                    Salary = (decimal?)p.Element("Salary") ?? 0m,
                    HireDate = (DateTime?)p.Element("HireDate") ?? DateTime.MinValue
                })
                .Where(x => x.Age > 30
                            && string.Equals(x.Department, "IT", StringComparison.OrdinalIgnoreCase)
                            && x.Salary > 5000m
                            && x.HireDate < cutoff)
                .ToList();

            var names = matches.Select(x => x.Name)
                               .Where(n => !string.IsNullOrEmpty(n))
                               .OrderBy(n => n)
                               .ToList();

            decimal total = matches.Sum(x => x.Salary);
            int count = matches.Count;
            decimal avg = count > 0 ? Math.Round(total / count, 2, MidpointRounding.AwayFromZero) : 0m;
            decimal max = count > 0 ? matches.Max(x => x.Salary) : 0m;

            var payload = new
            {
                Names = names,
                TotalSalary = total,
                AverageSalary = avg,
                MaxSalary = max,
                Count = count
            };

            return JsonSerializer.Serialize(payload);
        }
    }
}
