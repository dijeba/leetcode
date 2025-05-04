# https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/description/
from typing import List
from typing import Optional

class Solution:
    def twoSum(self, numbers: List[int], target: int) -> List[int]:        
        l = 1
        r = len(numbers)

        while l < r:
            sum = numbers[l - 1] + numbers[r - 1]

            if sum == target:
                return [l, r]
            elif target < sum:
                r -= 1
            else:
                l += 1

        return [l, r]