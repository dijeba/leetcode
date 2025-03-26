import unittest
from solution import Solution

class SolutionTests(unittest.TestCase):
    
    def test1(self):
        sut = Solution()
        self.assertEqual(sut.countSubstrings('abc'), 3)

    def test2(self):
        sut = Solution()
        self.assertEqual(sut.countSubstrings('aaa'), 6)

if __name__ == "__main__":
    unittest.main()