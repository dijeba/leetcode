namespace Leetcode.KidsWithCandies;

// Link: https://leetcode.com/problems/kids-with-the-greatest-number-of-candies/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies)
    {
        var result = new List<bool>(candies.Length);

        for (int i = 0; i < candies.Length; i++)
        {
            var current = candies[i] + extraCandies;

            if (current >= candies.Max())
            {
                result.Add(true);
            }
            else
            {
                result.Add(false);
            }
        }

        return result;
    }
}