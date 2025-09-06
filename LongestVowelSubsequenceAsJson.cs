using System;
using System.Collections.Generic;
using System.Text.Json;

namespace PusulaCaseSolutions
{
    public static class LongestVowelSubsequenceAsJson
    {
        public static string LongestVowelSubsequenceAsJsonMethod(List<string> words)
        {
            if (words == null || words.Count == 0)
                return JsonSerializer.Serialize(new List<object>());

            var results = new List<object>();

            foreach (var word in words)
            {
                if (string.IsNullOrEmpty(word))
                {
                    results.Add(new { word = word, sequence = "", length = 0 });
                    continue;
                }

                int bestStart = -1, bestLen = 0;
                int currStart = -1, currLen = 0;

                for (int i = 0; i < word.Length; i++)
                {
                    if (IsVowel(word[i]))
                    {
                        if (currLen == 0) currStart = i;
                        currLen++;
                    }
                    else
                    {
                        if (currLen > bestLen)
                        {
                            bestLen = currLen;
                            bestStart = currStart;
                        }
                        currLen = 0;
                        currStart = -1;
                    }
                }

                if (currLen > bestLen)
                {
                    bestLen = currLen;
                    bestStart = currStart;
                }

                string seq = (bestStart >= 0) ? word.Substring(bestStart, bestLen) : "";
                results.Add(new { word = word, sequence = seq, length = bestLen });
            }

            return JsonSerializer.Serialize(results);
        }

        private static bool IsVowel(char c)
        {
            char lower = char.ToLowerInvariant(c);
            return lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u';
        }
    }
}
