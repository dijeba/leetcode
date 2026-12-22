namespace LeetCode.GcdOfStrings;

// Link: https://leetcode.com/problems/greatest-common-divisor-of-strings/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public string GcdOfStrings(string str1, string str2)
    {
        if (str1 == str2)
        {
            return str1;
        }
        else if (str1.Length == str2.Length)
        {
            return "";
        }

        // 1. Get the smaller str (it should always be str2?)
        var small = str1.Length < str2.Length ? str1 : str2;
        var large = str1.Length > str2.Length ? str1 : str2;

        // 2. Check if str2 fits completely in str1 AND is the same
        //    a. If not, remove one letter from the end, and try again
        //    b. If yes, return x
        while (small.Length > 0 && large.Length > small.Length)
        {
            if (Divides(str1, small) && Divides(str2, small))
            {
                return small;
            }
            else
            {
                // a. Remove one letter from the end, and retry
                small = small.Remove(small.Length - 1);
            }
        }

        return "";
    }

    // Can s be built by repeating candidate?
    private bool Divides(string s, string candidate)
    {
        if (s.Length % candidate.Length != 0)
        {
            return false;
        }

        for (int i = 0; i < s.Length; i += candidate.Length)
        {
            if (s.Substring(i, candidate.Length) != candidate)
            {
                return false;
            }
        }

        return true;
    }
}