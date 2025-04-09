# https://leetcode.com/problems/container-with-most-water/description/?envType=problem-list-v2&envId=oizxjoit
from typing import List

class Solution:
    def maxArea(self, height: List[int]) -> int:
        # Brute force:
        # maxArea = 0

        # for x, y in enumerate(height):
        #     i = x + 1
        #     while (i < len(height)):
        #         b = i - x
        #         h = min(y, height[i])
        #         maxArea = max(maxArea, b * h)
        #         i += 1

        # return maxArea

        # Two pointers L, R:
        maxArea = 0

        r = len(height) - 1
        l = 0

        while r > l:
            b = r - l
            h = min(height[l], height[r])
            maxArea = max(maxArea, b * h)

            if height[l] > height[r]:
                r -= 1
            else:
                l += 1

        return maxArea