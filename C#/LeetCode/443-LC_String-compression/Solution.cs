using System.Text;

namespace LeetCode.StringCompression;

// Link: https://leetcode.com/problems/string-compression/description/?envType=study-plan-v2&envId=leetcode-75
// No me ha salido

public class Solution
{
    public int Compress(char[] chars)
    {
        int write = 0;
        int maxCount = 1;
        char prevElement = chars[0];

        for (int read = 1; read <= chars.Length; read++)
        {
            if (read < chars.Length && chars[read] == prevElement)
            {
                maxCount++;
            }
            else
            {
                chars[write] = prevElement;
                write++;

                if (maxCount > 1)
                {
                    foreach (char digit in maxCount.ToString())
                    {
                        chars[write] = digit;
                        write++;
                    }
                }

                if (read < chars.Length)
                {
                    prevElement = chars[read];
                    maxCount = 1;
                }
            }
        }

        return write;
    }
}