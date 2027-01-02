using LeetCode.EqualRowColumnPairs;

namespace LeetCode.Tests;

public class SolutionEqualRowColumnPairsTests
{
    [Fact]
    public void EqualPairsTests_1()
    {
        // Arrange
        int[][] grid = new int[][] {
            new int[] { 3, 2, 1 },
            new int[] { 1, 7, 6 },
            new int[] { 2, 7, 7 }
        };
        int expectedOutput = 1;

        // Act
        var solution = new Solution();
        var output = solution.EqualPairs(grid);

        // Assert
        Assert.Equal(output, expectedOutput);
    }

    [Fact]
    public void EqualPairsTests_2()
    {
        // Arrange
        int[][] grid = new int[][] {
            new int[] { 3, 1, 2, 2 },
            new int[] { 1, 4, 4, 5 },
            new int[] { 2, 4, 2, 2 },
            new int[] { 2, 4, 2, 2 } };
        int expectedOutput = 3;

        // Act
        var solution = new Solution();
        var output = solution.EqualPairs(grid);

        // Assert
        Assert.Equal(output, expectedOutput);
    }
}