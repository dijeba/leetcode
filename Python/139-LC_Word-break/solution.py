# https://leetcode.com/problems/word-break/?envType=problem-list-v2&envId=oizxjoit
# NOT DONE
from typing import List

class Solution:

    def wordBreak(self, s: str, wordDict: List[str]) -> bool:
        # Attempt 1, didn't work:
        # word_dict = set(wordDict)
        # resulting_str = ""

        # for c in s:
        #     resulting_str += c
        #     if resulting_str in word_dict:
        #         resulting_str = ""

        # return len(resulting_str) == 0

        # Attempt 2:
        # resulting_s = s

        # while (len(wordDict) > 0):
        #     word = wordDict.pop(0)

        #     index = resulting_s.find(word)

        #     while index != -1:
        #         resulting_s = resulting_s.replace(word, "")

        #         if resulting_s == "":
        #             return True
                
        #         index = resulting_s.find(word)

        # Attempt 3 (Neetcode):
        for word in wordDict:
            resulting_s = s

            


            i = len(word)
            temp = s[:i]

        return False
    
    def findSubstr(self, s: str, words: List[str]):
        temp_s = s
        for word in words:
            i = len(word)

            if temp_s.find(word) is not -1:
                temp_s = temp_s.replace(word, "")


            while len(temp_s) > 0:
                if len(temp_s) >= i:
                    break

                if temp_s.find(word) is not -1:
                    temp_s = temp_s.replace(word, "")