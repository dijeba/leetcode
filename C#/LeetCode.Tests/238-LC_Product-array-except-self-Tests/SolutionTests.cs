using LeetCode.ProductArrayExceptSelf;

namespace LeetCode.Tests;

public class SolutionProductExceptSelfTests
{
    [Fact]
    public void ProductExceptSelf_1()
    {
        // Arrange
        int[] s = [1, 2, 3, 4];
        int[] expectedResult = [24, 12, 8, 6];

        // Act
        var solution = new Solution();
        var output = solution.ProductExceptSelf(s);

        // Assert
        Assert.Equal(expectedResult, output);
    }

    [Fact]
    public void ProductExceptSelf_2()
    {
        // Arrange
        int[] s = [-1, 1, 0, -3, 3];
        int[] expectedResult = [0, 0, 9, 0, 0];

        // Act
        var solution = new Solution();
        var output = solution.ProductExceptSelf(s);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}