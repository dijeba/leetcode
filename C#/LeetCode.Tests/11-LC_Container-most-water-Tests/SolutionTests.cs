using LeetCode.ContainerMostWater;

namespace LeetCode.Tests;

public class SolutionMaxAreaTests
{
    [Fact]
    public void MaxArea_1()
    {
        // Arrange
        int[] height = [1, 8, 6, 2, 5, 4, 8, 3, 7];
        var expectedResult = 49;

        // Act
        var solution = new Solution();
        var output = solution.MaxArea(height);

        // Assert
        Assert.Equal(expectedResult, output);
    }

    [Fact]
    public void MaxArea_2()
    {
        // Arrange
        int[] height = [1, 1];
        var expectedResult = 1;

        // Act
        var solution = new Solution();
        var output = solution.MaxArea(height);

        // Assert
        Assert.Equal(expectedResult, output);
    }

    [Fact]
    public void MaxArea_3()
    {
        // Arrange
        int[] height = [8, 7, 2, 1];
        var expectedResult = 7;

        // Act
        var solution = new Solution();
        var output = solution.MaxArea(height);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}