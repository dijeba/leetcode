# https://leetcode.com/problems/longest-consecutive-sequence/description/?envType=problem-list-v2&envId=oizxjoit
from typing import List

class Solution:
    def longestConsecutive(self, nums: List[int]) -> int:
        max_streak = 0
        streak = 0
        temp_nums: list[int] = []

        for i, n in enumerate(sorted(nums)):
            if not temp_nums:
                temp_nums.append(n)
                streak += 1
                max_streak = max(max_streak, streak)
                continue
            
            result = n - temp_nums[i - 1]
            
            if result == 1:
                streak += 1
            elif result == 0:
                pass
            else:
                streak = 1
            
            temp_nums.append(n)
            max_streak = max(max_streak, streak)

        return max_streak