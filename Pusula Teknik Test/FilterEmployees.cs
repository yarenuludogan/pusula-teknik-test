using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
	public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
	{
		var filtered = employees
			.Where(e =>
				e.Age >= 25 && e.Age <= 40 &&
				(e.Department == "IT" || e.Department == "Finance") &&
				e.Salary >= 5000 && e.Salary <= 9000 &&
				e.HireDate > new DateTime(2017, 1, 1)
			)
			.ToList();

		bool hasEmployees = filtered.Any();

		var names = filtered
			.Select(e => e.Name)
			.OrderByDescending(n => n.Length)
			.ThenBy(n => n)
			.ToList();

		var totalSalary = filtered.Sum(e => e.Salary);
		var averageSalary = hasEmployees ? Math.Round(filtered.Average(e => e.Salary), 2) : 0;
		var minSalary = hasEmployees ? filtered.Min(e => e.Salary) : 0;
		var maxSalary = hasEmployees ? filtered.Max(e => e.Salary) : 0;
		var count = filtered.Count;

		var result = new
		{
			Names = names,
			TotalSalary = totalSalary,
			AverageSalary = averageSalary,
			MinSalary = minSalary,
			MaxSalary = maxSalary,
			Count = count
		};

		return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
	}
}
