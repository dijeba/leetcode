# https://leetcode.com/problems/3sum/description/?envType=problem-list-v2&envId=oizxjoit
from typing import List

class Solution:
    # Brute force (it works but it's n^3 and it doesn't pass the lasts tests)
    # def threeSum(self, nums: List[int]) -> List[List[int]]:
    #     solution_list: List[List[int]] = []

    #     n_elements = len(nums)

    #     for a in range(0, n_elements):
    #         for b in range(1, n_elements):
    #             for c in range(2, n_elements):
    #                 if a == b or a == c or b == c or b < a or c < b or c < a:
    #                     continue
    #                 if nums[a] + nums[b] + nums[c] == 0:
    #                     solution_list.append([nums[a], nums[b], nums[c]])

    #     # Clean up the lists by removing duplicates:
    #     seen = set()
    #     unique_list = []

    #     for sublist in solution_list:
    #         sublist_sorted = sublist
    #         sublist_sorted.sort()
    #         t = tuple(sublist_sorted)

    #         if t not in seen:
    #             seen.add(t)
    #             unique_list.append(sublist)
        
    #     return unique_list

     def threeSum(self, nums: List[int]) -> List[List[int]]:
        res = []
        nums.sort()

        for i, a in enumerate(nums):
            if i > 0 and a == nums[i - 1]:
                continue # si estamos al final, continue
               
            l = i + 1
            r = len(nums) - 1

            while l < r:
                threesum = a + nums[l] + nums[r]

                if threesum == 0:
                    res.append([a, nums[l], nums[r]])
                    l += 1
                    while nums[l] == nums[l - 1] and l < r:
                        l += 1 # esto evita los duplicados
                elif threesum > 0:
                    r -= 1
                else: # if threesum < 0
                    l += 1

        return res    

    
    # def exist_list(self, list: List[int], lists: List[List[int]]) -> bool:
    #     # We know that each list is made of 3 elements
    #     dict = {0: False, 1: False, 2: False}

    #     for l in lists:
    #         for i, n in enumerate(list):
    #             if n == l[0] or n == l[1] or n == l[2]:
    #                 dict[i] = True
    #         if all(flag == True for flag in dict.values):
    #             return True
    #         else:
    #             return False