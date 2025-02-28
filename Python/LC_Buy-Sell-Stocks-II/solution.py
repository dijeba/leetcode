# https://leetcode.com/problems/best-time-to-buy-and-sell-stock-ii/
from typing import List

class Solution:
    def maxProfit(self, prices: List[int]) -> int:
        profit = 0

        for i in range(0, len(prices)):
            if i == (len(prices) - 1):
                break

            dayProfit = prices[i + 1] - prices[i]

            if dayProfit > 0:
                profit += dayProfit

        return profit