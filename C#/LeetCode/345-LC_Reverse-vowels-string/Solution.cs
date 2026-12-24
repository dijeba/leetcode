using System.Text;

namespace LeetCode.ReverseVowels;

// Link: https://leetcode.com/problems/reverse-vowels-of-a-string/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public string ReverseVowels(string s)
    {
        var mutableString = new StringBuilder(s);

        var characters = s.ToList();

        var vocals = new Dictionary<int, char>();

        var index = -1;
        for (int i = 0; i < characters.Count(); i++)
        {
            if (this.IsVocal(characters[i]))
            {
                index += 1;
                vocals[index] = characters[i];
            }
        }

        index = vocals.Count();

        for (int i = 0; i < mutableString.Length; i++)
        {
            if (this.IsVocal(mutableString[i]))
            {
                index -= 1;
                mutableString[i] = vocals[index];
            }
        }

        return mutableString.ToString();
    }

    private bool IsVocal(char c)
    {
        switch (c)
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
            case 'A':
            case 'E':
            case 'I':
            case 'O':
            case 'U':
                return true;
            default:
                return false;
        }
    }
}