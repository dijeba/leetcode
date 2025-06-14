# https://leetcode.com/problems/subsets/description/
# explanation with diagram to decide whether to include it or not: https://www.youtube.com/watch?v=REOH22Xwdkk
from typing import List

class Solution:
    def subsets(self, nums: List[int]) -> List[List[int]]:
        res = []
        subset = []

        def dfs(i):
            if i >= len(nums):
                res.append(subset.copy())
                return
            
            # include the number:
            subset.append(nums[i])
            dfs(i + 1)

            # not include the number:
            subset.pop()
            dfs(i + 1)

        dfs(0)
        return res