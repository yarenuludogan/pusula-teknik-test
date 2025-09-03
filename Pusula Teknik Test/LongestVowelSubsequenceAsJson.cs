using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
	public static string LongestVowelSubsequenceAsJson(List<string> words)
	{
		var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };
		var results = new List<object>();

		foreach (var word in words)
		{
			int maxLen = 0, currLen = 0;
			int maxStart = -1, currStart = -1;

			for (int i = 0; i < word.Length; i++)
			{
				if (vowels.Contains(char.ToLower(word[i])))
				{
					if (currLen == 0) currStart = i;
					currLen++;
				}
				else
				{
					if (currLen > maxLen)
					{
						maxLen = currLen;
						maxStart = currStart;
					}
					currLen = 0;
				}
			}

			if (currLen > maxLen)
			{
				maxLen = currLen;
				maxStart = currStart;
			}

			string sequence = (maxStart != -1) ? word.Substring(maxStart, maxLen) : "";

			results.Add(new
			{
				word,
				sequence,
				length = sequence.Length
			});
		}

		return JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
	}

	static void Main()
	{
		var testCases = new List<List<string>>
		{
			new List<string> { "aeiou", "bcd", "aaa" },
			new List<string> { "miscellaneous", "queue", "sky", "cooperative" },
			new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" },
			new List<string> { "algorithm", "education", "idea", "strength" },
			new List<string> {}
		};

		for (int i = 0; i < testCases.Count; i++)
		{
			Console.WriteLine($"Giriş {i + 1}: {JsonSerializer.Serialize(testCases[i])}");
			string result = LongestVowelSubsequenceAsJson(testCases[i]);
			Console.WriteLine($"Çıkış {i + 1}:\n{result}\n");
		}
	}
}
