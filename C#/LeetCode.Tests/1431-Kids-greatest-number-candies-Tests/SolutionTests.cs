using Leetcode.KidsWithCandies;

namespace LeetCode.Tests;

public class SolutionKidsWithCandiesTests
{
    [Fact]
    public void KidsWithCandies()
    {
        // Arrange
        int[] candies = new int[] { 2, 3, 5, 1, 3 };
        int extraCandies = 3;
        var expectedResult = new List<bool>([true, true, true, false, true]);

        // Act
        var solution = new Solution();
        var output = solution.KidsWithCandies(candies, extraCandies);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}