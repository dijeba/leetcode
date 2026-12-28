namespace Leetcode.MoveZeroes;

// Link: https://leetcode.com/problems/move-zeroes/?envType=study-plan-v2&envId=leetcode-75

public class Solution {
    public void MoveZeroes(int[] nums)
    {
        // Input: nums = [0,1,0,3,12]
        // Output: [1,3,12,0,0]

        int read = 0;
        int write = 0;

        while (read < nums.Length)
        {
            if (nums[read] == 0)
            {
                read += 1;
            }
            else
            {
                int temp = nums[write];
                nums[write] = nums[read];
                nums[read] = temp;
                write += 1;
                read += 1;
            }
        }
    }
}