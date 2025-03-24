import unittest
from solution import Solution

class SolutionTests(unittest.TestCase):
    def test1(self):
        sut = Solution()
        self.assertEqual(sut.isPalindrome("A man, a plan, a canal: Panama"), True)

    def test2(self):
        sut = Solution()
        self.assertEqual(sut.isPalindrome("race a car"), False)

    def test3(self):
        sut = Solution()
        self.assertEqual(sut.isPalindrome(" "), True)

    def test4(self):
        sut = Solution()
        self.assertEqual(sut.isPalindrome("0P"), False)

if __name__ == "__main__":
    unittest.main()