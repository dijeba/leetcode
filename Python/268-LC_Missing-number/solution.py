# https://leetcode.com/problems/missing-number/description/?envType=problem-list-v2&envId=oizxjoit
from typing import List

class Solution:
    def missingNumber(self, nums: List[int]) -> int:
        nums_set = set(nums)

        # Special case: lookup 0
        if 0 not in nums_set:
            return 0
        
        max_number = max(nums)

        for i in range(0, max_number):
            if i not in nums_set:
                return i
        
        return max_number + 1