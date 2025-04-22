# https://leetcode.com/problems/linked-list-cycle/description/?envType=problem-list-v2&envId=oizxjoit
from typing import List
from typing import Optional

class ListNode:
    def __init__(self, x):
        self.val = x
        self.next = None

class Solution:
    
    def hasCycle(self, head: Optional[ListNode]) -> bool:
        
        # 2P, a fast and a "slow" (it would be normal rather than "slow") pointer
        fast = head
        slow = head

        while fast is not None:
            if fast == slow:
                return True
            slow = slow.next
            fast = fast.next.next
                
        return False
    
    # [-21,10,17,8,4,26,5,35,33,-7,-16,27,-12,6,29,-12,5,9,20,14,14,2,13,-24,21,23,-21,5]