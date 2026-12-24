using LeetCode.ReverseVowels;

namespace LeetCode.Tests;

public class SolutionReverseVowelsTests
{
    [Fact]
    public void ReverseVowels_1()
    {
        // Arrange
        var s = "IceCreAm"; // IxexxeAx -> xAexxexI
        var expectedResult = "AceCreIm";

        // Act
        var solution = new Solution();
        var output = solution.ReverseVowels(s);

        // Assert
        Assert.Equal(expectedResult, output);
    }

    [Fact]
    public void ReverseVowels_2()
    {
        // Arrange
        var s = "leetcode";
        var expectedResult = "leotcede";

        // Act
        var solution = new Solution();
        var output = solution.ReverseVowels(s);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}