using System.Runtime.InteropServices;

namespace LeetCode.MaxAvgSubarrayI;

// Link: https://leetcode.com/problems/maximum-average-subarray-i/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public double FindMaxAverage(int[] nums, int k)
    {
        if (nums.Length == 1)
        {
            return nums[0];
        }

        int i = 0;
        int k2 = k;
        double max = 0;
        int prev = 0;

        int sum = 0;
        for (int j = 0; j < k2; j++)
        {
            sum += nums[j];
        }

        max = sum;
        prev = nums[i];
        i++;

        while (k2 < nums.Length)
        {
            sum -= prev;
            prev = nums[i];

            sum += nums[k2];

            max = Math.Max(max, sum);

            i++;
            k2++;
        }

        return max / k;
    }

    // Good, but the last test fails due to the inner for loop
    public double FindMaxAverage_old(int[] nums, int k)
    {
        int i = 0;
        List<double> avgs = new List<double>(nums.Length / k);

        while ((i + k) <= nums.Length)
        {
            int sum = 0;

            for (int j = i; j < (i + k); j++)
            {
                sum += nums[j];
            }

            avgs.Add((double)sum / k);
            i++;
        }

        return avgs.Max();
    }
}