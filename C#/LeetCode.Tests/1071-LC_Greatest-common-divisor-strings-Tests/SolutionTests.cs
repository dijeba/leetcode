using LeetCode.GcdOfStrings;

namespace LeetCode.Tests;

public class SolutionGcdOfStringsTests
{
    [Fact]
    public void GcdOfStrings()
    {
        // Arrange
        var str1 = "ABABAB";
        var str2 = "ABAB";
        var expectedResult = "AB";

        // Act
        var solution = new Solution();
        var output = solution.GcdOfStrings(str1, str2);

        // Assert
        Assert.Equal(expectedResult, output);
    }
}