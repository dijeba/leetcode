import unittest
from solution import Solution

class SolutionTests(unittest.TestCase):
    
    def test1(self):
        sut = Solution()
        self.assertEqual(sut.twoSum([2, 7, 11, 15], 9), [1, 2])

    def test2(self):
        sut = Solution()
        self.assertEqual(sut.twoSum([2,3,4], 6), [1, 3])

    def test3(self):
        sut = Solution()
        self.assertEqual(sut.twoSum([-1, 0], -1), [1, 2])

if __name__ == "__main__":
    unittest.main()