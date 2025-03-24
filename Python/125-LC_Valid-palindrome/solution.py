# https://leetcode.com/problems/valid-palindrome/description/?envType=problem-list-v2&envId=oizxjoit

class Solution:
    
    def isPalindrome(self, s: str) -> bool:
        # 1. Convert to lowercase.
        lower_cased = s.lower()

        # 2. Remove non-alphanumeric chars.
        alphan = ""

        for c in lower_cased:
            if c.isalpha() or c.isnumeric():
                alphan += c
        
        if len(alphan) == 0:
            return True

        # 3. Put it backwards, and check if it's the same.
        reversed = ""

        i = len(alphan) - 1

        while i >= 0:
            reversed += alphan[i]
            i -= 1

        return alphan == reversed