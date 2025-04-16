import unittest
from typing import List
from solution import Solution

class SolutionTests(unittest.TestCase):

    # def test1(self):
    #     sut = Solution()
    #     self.assertEqual(sut.wordBreak(s="leetcode", wordDict=["leet", "code"]), True)

    # def test2(self):
    #     sut = Solution()
    #     self.assertEqual(sut.wordBreak(s="applepenapple", wordDict=["apple","pen"]), True)

    # def test3(self):
    #     sut = Solution()
    #     self.assertEqual(sut.wordBreak(s="catsandog", wordDict=["cats","dog","sand","and","cat"]), False)

    # def test4(self):
    #     sut = Solution()
    #     self.assertEqual(sut.wordBreak(s="aaaaaaa", wordDict=["aaaa","aaa"]), True)

    def test5(self):
        sut = Solution()
        self.assertEqual(sut.wordBreak(s="cars", wordDict=["car","ca", "rs"]), True)


if __name__ == "__main__":
    unittest.main()