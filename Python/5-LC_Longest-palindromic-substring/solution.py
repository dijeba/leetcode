# https://leetcode.com/problems/longest-palindromic-substring/?envType=problem-list-v2&envId=oizxjoit
from typing import List

class Solution:
    def longestPalindrome(self, s: str) -> str:
        longest: list[str] = []
        temp = ""
        current_max = 0

        i = 0
        while i < len(s):
            temp = s[i:]

            if len(temp) < current_max:
                break # exit early (to improve efficiency)

            temp_j = ""
            j = 0
            while j < len(temp):
                temp_j += temp[j]

                if self.is_palindrome(temp_j):
                    current_max = max(current_max, len(temp_j))
                    longest.append(temp_j)
                
                j += 1
            i += 1

        longest_str = ""
        longest_str_count = 0
        
        for s in longest:
            if len(s) > longest_str_count:
                longest_str = s
                longest_str_count = len(s)

        return longest_str

    def is_palindrome(self, s: str) -> bool:        
        if len(s) == 1:
            return True

        reversed = s[::-1]

        return s == reversed