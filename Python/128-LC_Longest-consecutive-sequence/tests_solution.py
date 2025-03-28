import unittest
from solution import Solution

class SolutionTests(unittest.TestCase):

    def test1(self):
        sut = Solution()
        nums = [100,4,200,1,3,2]
        self.assertEqual(sut.longestConsecutive(nums), 4)

    def test2(self):
        sut = Solution()
        nums = [1,0,1,2]
        self.assertEqual(sut.longestConsecutive(nums), 3)

    def test3(self):
        sut = Solution()
        nums = [0,3,7,2,5,8,4,6,0,1]
        self.assertEqual(sut.longestConsecutive(nums), 9)

    def test4(self):
        sut = Solution()
        nums = [0]
        self.assertEqual(sut.longestConsecutive(nums), 1)

    def test5(self):
        sut = Solution()
        nums = [9,1,4,7,3,-1,0,5,8,-1,6]
        self.assertEqual(sut.longestConsecutive(nums), 7)

if __name__ == "__main__":
    unittest.main()