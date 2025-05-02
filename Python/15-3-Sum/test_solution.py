import unittest
from typing import List
from typing import Optional
from solution import Solution

class SolutionTests(unittest.TestCase):

    def test1(self):
        sut = Solution()
        nums = [-1,0,1,2,-1,-4]
        self.assertEqual(sut.threeSum(nums=nums), [[-1,0,1], [-1,-1,2]])

    def test2(self):
        sut = Solution()
        nums = [0,1,1]
        self.assertEqual(sut.threeSum(nums=nums), [])

    def test3(self):
        sut = Solution()
        nums = [0,0,0]
        self.assertEqual(sut.threeSum(nums=nums), [[0,0,0]])

if __name__ == "__main__":
    unittest.main()