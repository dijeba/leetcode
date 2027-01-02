namespace LeetCode.EqualRowColumnPairs;

// Link: https://leetcode.com/problems/equal-row-and-column-pairs/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution
{
    public int EqualPairs(int[][] grid)
    {
        int n = grid.Length;
        var rowCounts = new Dictionary<string, int>();

        // 1. Count how many times each row appears
        foreach (int[] row in grid)
        {
            string key = string.Join(",", row);
            rowCounts[key] = rowCounts.GetValueOrDefault(key) + 1;
        }

        int pairs = 0;

        // 2. Build each column and look up matching rows
        for (int col = 0; col < n; col++)
        {
            var column = new int[n];

            for (int row = 0; row < n; row++)
            {
                column[row] = grid[row][col];
            }

            pairs += rowCounts.GetValueOrDefault(string.Join(",", column));
        }

        return pairs;
    }

    // Not working
    public int EqualPairs_old(int[][] grid)
    {
        int pairs = 0;
        List<int[]> lists = new List<int[]>(grid.Length * 2);

        for (int i = 0; i < grid.Length; i++)
        {
            int[] list = grid[i];

            if (lists.Contains(list))
            {
                pairs++;
            }

            lists.Add(list);
        }

        int[][] columnsArray = new int[grid[0].Length][];

        for (int i = 0; i < columnsArray.Length; i++)
        {
            columnsArray[i] = new int[grid.Length];
        }

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid.Length; j++)
            {
                int element = grid[i][j];
                columnsArray[j][i] = element;
            }
        }

        for (int i = 0; i < columnsArray.Length; i++)
        {
            int[] list = columnsArray[i];

            foreach (int[] a in lists)
            {
                if (list.SequenceEqual(a))
                {
                    pairs++;
                }
            }
            lists.Add(list);
        }

        return pairs;
    }
}