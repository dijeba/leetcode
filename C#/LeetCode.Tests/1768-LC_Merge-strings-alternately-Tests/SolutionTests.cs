using LeetCode.MergeAlternately;

namespace LeetCode.Tests;

public class SolutionTests
{
    [Fact]
    public void MergeAlternatelyTests()
    {
        // Arrange
        var word1 = "abc";
        var word2 = "pqr";
        var expectedResult = "apbqcr";

        // Act
        var solution = new Solution();
        var stringSolution = solution.MergeAlternately(word1, word2);

        // Assert
        Assert.Equal(expectedResult, stringSolution);
    }
}