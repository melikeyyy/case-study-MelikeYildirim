using System;
using System.Collections.Generic;
using System.Text.Json;

namespace PusulaCaseSolutions
{
    public static class MaxIncreasingSubArrayAsJson
    {
        public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                return JsonSerializer.Serialize(new List<int>());

            int bestStart = 0, bestLen = 1;
            long bestSum = numbers[0];

            int currStart = 0;
            long currSum = numbers[0];

            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > numbers[i - 1])
                {
                    currSum += numbers[i];
                }
                else
                {
                    int currLen = i - currStart;
                    if (currSum > bestSum || (currSum == bestSum && currLen > bestLen))
                    {
                        bestSum = currSum;
                        bestStart = currStart;
                        bestLen = currLen;
                    }
                    currStart = i;
                    currSum = numbers[i];
                }
            }

            int lastLen = numbers.Count - currStart;
            if (currSum > bestSum || (currSum == bestSum && lastLen > bestLen))
            {
                bestSum = currSum;
                bestStart = currStart;
                bestLen = lastLen;
            }

            var result = numbers.GetRange(bestStart, bestLen);
            return JsonSerializer.Serialize(result);
        }
    }
}

