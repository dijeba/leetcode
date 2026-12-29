using LeetCode.StringCompression;

namespace LeetCode.Tests;

public class SolutionCompressTests
{
    [Fact]
    public void Compress_1()
    {
        // Arrange
        char[] chars = new char[] { 'a', 'a', 'b', 'b', 'c', 'c', 'c' };
        var expectedResult = 6;

        // Act
        var solution = new Solution();
        var output = solution.Compress(chars);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}