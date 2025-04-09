import unittest
from typing import List
from typing import Optional
from solution import Solution

class SolutionTests(unittest.TestCase):

    def test1(self):
        sut = Solution()
        input: List[int] = [1,8,6,2,5,4,8,3,7]
        self.assertEqual(sut.maxArea(input), 49)

    def test2(self):
        sut = Solution()
        input: List[int] = [1,1]
        self.assertEqual(sut.maxArea(input), 1)

    def test3(self):
        sut = Solution()
        input: List[int] = [1,2,3,1,1,1,3,1,1,1]
        self.assertEqual(sut.maxArea(input), 12)


if __name__ == "__main__":
    unittest.main()