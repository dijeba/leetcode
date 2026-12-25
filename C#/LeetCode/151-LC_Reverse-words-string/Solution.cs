using System.IO.Compression;
using System.Text;
using Microsoft.VisualBasic;

namespace LeetCode.ReverseWordsString;

// Link: https://leetcode.com/problems/reverse-words-in-a-string/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public string ReverseWords(string s)
    {
        // Clean up extra spaces
        var cleaned = this.TrimExtraSpaces(s);

        /* Fill a dictionary like this:
            dict = {
                1: "the",
                2: "sky",
                3: "is",
                4: "blue"
            }

            dict.count().reversed()
            for i = dict.Count(); i < dict.count(); i--
                dict[i] = solution.append() + " "
        */

        string[] words = cleaned.Split(' ');
        var myDict = new Dictionary<int, string>();

        foreach (var (i, w) in words.Index())
        {
            myDict[i + 1] = w;
        }

        var totalWords = myDict.Count();
        var solution = new StringBuilder();

        for (int i = totalWords; i > 0; i--)
        {
            solution.Append(myDict[i]);
            solution.Append(' ');
        }

        return solution.ToString().Trim();
    }

    private string TrimExtraSpaces(string s)
    {
        var solution = new StringBuilder(s);

        if (solution[0] == ' ')
        {
            solution.Remove(0, 1);
            return this.TrimExtraSpaces(solution.ToString());
        }
        else if (solution[solution.Length - 1] == ' ')
        {
            solution.Remove(solution.Length - 1, 1);
            return this.TrimExtraSpaces(solution.ToString());
        }

        if (this.AreThereAnyDoubleSpaces(solution.ToString()))
        {
            solution = new StringBuilder(this.TrimDoubleSpaces(solution.ToString()));
        }

        return solution.ToString();
    }

    private bool AreThereAnyDoubleSpaces(string d)
    {
        char prev = 'c';

        foreach (char c in d)
        {
            if (c == ' ' && prev == ' ')
            {
                return true;
            }
            else
            {
                prev = c;
            }
        }

        return false;
    }

    private string TrimDoubleSpaces(string d)
    {
        char prev = 'c';
        var solution = new StringBuilder();

        foreach (char c in d)
        {
            if (c == ' ' && prev == ' ')
            {
                continue;
            }
            else
            {
                solution.Append(c);
                prev = c;
            }
        }

        return solution.ToString();
    }
}