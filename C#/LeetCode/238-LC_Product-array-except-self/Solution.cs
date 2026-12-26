namespace LeetCode.ProductArrayExceptSelf;

// Link: https://leetcode.com/problems/product-of-array-except-self/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    // More performant version (otherwise Leetcode doesn't accept it)
    public int[] ProductExceptSelf(int[] nums)
    {
        int left = 1;
        int right = 1;
        int[] answer = new int[nums.Length];

        // [7, 2, 3, 4]

        for (int i = 0; i < nums.Length; i++)
        {
            answer[i] = left;
            left *= nums[i];
        }

        for (int i = nums.Length - 1; i >= 0; i--)
        {
            answer[i] *= right;
            right *= nums[i];
        }

        return answer;
    }

    public int[] ProductExceptSelf_Old(int[] nums)
    {
        /*
        for loop over [1,2,3,4]:
            left: 1
            right: 4*3*2

            left: 1
            right: 3*4

            left: 1*2
            right: 4

            left: 1*2*3
            right: 1

        result: [24, 12, 8, 6]

        */

        int left = 1;
        int right = 1;
        int[] answer = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++)
        {
            for (int l = 0; l < i; l++)
            {
                left *= nums[l];
            }

            for (int r = nums.Length - 1; r > i; r--)
            {
                right *= nums[r];
            }

            answer[i] = left * right;

            left = 1;
            right = 1;
        }

        return answer;
    }
}