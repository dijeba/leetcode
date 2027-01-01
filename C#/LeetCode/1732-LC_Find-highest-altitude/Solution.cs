namespace LeetCode.FindHighestAltitude;

// Link: https://leetcode.com/problems/find-the-highest-altitude/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public int LargestAltitude(int[] gain)
    {
        int max = 0;
        int sum = 0;

        foreach (int g in gain)
        {
            sum += g;
            max = Math.Max(max, sum);
        }

        return max;
    }
}