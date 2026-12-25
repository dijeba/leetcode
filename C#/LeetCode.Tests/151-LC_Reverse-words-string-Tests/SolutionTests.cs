using LeetCode.ReverseWordsString;

namespace LeetCode.Tests;

public class SolutionReverseWordsStringTests
{
    [Fact]
    public void ReverseWordString_1()
    {
        // Arrange
        var s = "the sky is blue";
        var expectedResult = "blue is sky the";

        // Act
        var solution = new Solution();
        var output = solution.ReverseWords(s);

        // Assert
        Assert.Equal(expectedResult, output);
    }

    [Fact]
    public void ReverseWordString_2()
    {
        // Arrange
        var s = "a good   example";
        var expectedResult = "example good a";

        // Act
        var solution = new Solution();
        var output = solution.ReverseWords(s);

        // Assert
        Assert.Equal(expectedResult, output);
    }

    // [Fact]
    // public void ReverseWordString_3()
    // {
    //     // Arrange
    //     var s = "  hello world  ";
    //     var expectedResult = "world hello";

    //     // Act
    //     var solution = new Solution();
    //     var output = solution.ReverseWords(s);

    //     // Assert
    //     Assert.Equal(expectedResult, output);
    // }
}