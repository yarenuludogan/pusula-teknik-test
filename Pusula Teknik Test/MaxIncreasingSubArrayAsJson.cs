using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return JsonSerializer.Serialize(new List<int>());

        var maxArray = new List<int>();
        var nextArray = new List<int> { numbers[0] };
        int maxSum = 0;
        int currentSum = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                nextArray.Add(numbers[i]);
                currentSum += numbers[i];
            }
            else
            {
                if (currentSum > maxSum)
                {
                    maxSum = currentSum;
                    maxArray = new List<int>(nextArray);
                }

                nextArray = new List<int> { numbers[i] };
                currentSum = numbers[i];
            }
        }

        if (currentSum > maxSum)
            maxArray = new List<int>(nextArray);

        return JsonSerializer.Serialize(maxArray);
    }
}
