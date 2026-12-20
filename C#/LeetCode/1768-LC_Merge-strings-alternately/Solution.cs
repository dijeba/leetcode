namespace LeetCode.MergeAlternately;

// Link: https://leetcode.com/problems/merge-strings-alternately/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        int index = 0;

        int limit = Math.Max(word1.Length, word2.Length);

        string solution = "";

        while (index < limit)
        {
            var w1 = word1.ElementAtOrDefault(index);

            if (w1 != default)
            {
                solution += w1;
            }

            var w2 = word2.ElementAtOrDefault(index);

            if (w2 != default)
            {
                solution += w2;
            }

            index++;
        }

        return solution;
    }
}