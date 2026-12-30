using LeetCode.MaxAvgSubarrayI;

namespace LeetCode.Tests;

public class SolutionFindMaxAvgITests
{
    [Fact]
    public void FindMaxAverage()
    {
        // Arrange
        int[] nums = new int[] { 1, 12, -5, -6, 50, 3 };
        int k = 4;
        var expectedResult = 12.75;

        // Act
        var solution = new Solution();
        var output = solution.FindMaxAverage(nums, k);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}