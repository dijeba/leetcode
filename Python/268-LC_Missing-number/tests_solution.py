import unittest
from typing import List
from solution import Solution

class SolutionTests(unittest.TestCase):
    
    def test(self):
        sut = Solution()
        self.assertEqual(sut.missingNumber(nums=[3,0,1]), 2)

    def test2(self):
        sut = Solution()
        self.assertEqual(sut.missingNumber(nums=[0,1]), 2)

    def test3(self):
        sut = Solution()
        self.assertEqual(sut.missingNumber(nums=[9,6,4,2,3,5,7,0,1]), 8)


if __name__ == "__main__":
    unittest.main()