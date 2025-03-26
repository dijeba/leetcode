# https://leetcode.com/problems/palindromic-substrings/?envType=problem-list-v2&envId=oizxjoit

class Solution:
    def countSubstrings(self, s: str) -> int:
        p_number = 0
        
        i = 0
        while i < len(s):
            temp_string = s[i:]

            palindromic_string = ""
            for c in temp_string:
                palindromic_string += c
                if self.is_palindrome(palindromic_string):
                    p_number += 1
                else:
                    break
                
            i += 1
        return p_number
    
    def is_palindrome(self, s: str) -> bool:        
        if len(s) == 1:
            return True

        reversed = s[::-1]

        return s == reversed