using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

class Program
{
	public static string FilterPeopleFromXml(string xmlData)
	{
		var people = XDocument.Parse(xmlData)
			.Descendants("Person")
			.Select(p => new
			{
				Name = p.Element("Name")?.Value,
				Age = int.Parse(p.Element("Age")?.Value ?? "0"),
				Department = p.Element("Department")?.Value,
				Salary = int.Parse(p.Element("Salary")?.Value ?? "0"),
				HireDate = DateTime.Parse(p.Element("HireDate")?.Value ?? "1900-01-01")
			})
			.Where(p =>
				p.Age > 30 &&
				p.Department == "IT" &&
				p.Salary > 5000 &&
				p.HireDate < new DateTime(2019, 1, 1)
			)
			.ToList();

		var result = new
		{
			Names = people.Select(p => p.Name).OrderBy(n => n).ToList(),
			TotalSalary = people.Sum(p => p.Salary),
			AverageSalary = people.Any() ? (int)people.Average(p => p.Salary) : 0,
			MaxSalary = people.Any() ? people.Max(p => p.Salary) : 0,
			Count = people.Count
		};

		return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
}
