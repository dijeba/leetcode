namespace LeetCode.ContainerMostWater;

// Link: https://leetcode.com/problems/container-with-most-water/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public int MaxArea(int[] height)
    {
        int right = height.Length - 1;
        int left = 0;
        List<int> areas = new List<int>(height.Length);

        while (left < right)
        {
            // Calculate area of water
            int maxHeight = Math.Min(height[left], height[right]);
            int aBase = right - left;
            int area = aBase * maxHeight;

            // Store it in array
            areas.Add(area);

            // if left < right: left += 1
            // if right < left: right += 1
            if (height[left] <= height[right])
            {
                left += 1;
            }
            else
            {
                right -= 1;
            }
        }

        return areas.Max();
    }
}