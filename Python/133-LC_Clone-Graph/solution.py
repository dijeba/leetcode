# https://leetcode.com/problems/clone-graph/description/?envType=problem-list-v2&envId=oizxjoit
from typing import List
from typing import Optional

    # Definition for a Node:
class Node:
     def __init__(self, val = 0, neighbors = None):
        self.val = val
        self.neighbors = neighbors if neighbors is not None else []

class Solution:
    def cloneGraph(self, node: Optional['Node']) -> Optional['Node']:
        # Mine (doesn't work):

        # if node is None:
        #     return []
        
        # if len(node.neighbors) == 0:
        #     return [[]]
        
        # new_node: Node
        
        # for i, n in node.neighbors:
        #     new_node = Node(val=i + 1)
        #     new_node.neighbors = []
        #     new_node.neighbors.append(self.cloneGraph(n))
        
        # return new_node

        # By ChatGPT (and understood later)

        if not node:
            return None

        cloned = {}  # Map from original node to cloned node

        def dfs(n: 'Node') -> 'Node':
            if n in cloned:
                return cloned[n]

            copy = Node(n.val)
            cloned[n] = copy

            for neighbor in n.neighbors:
                copy.neighbors.append(dfs(neighbor))
            
            return copy

        return dfs(node)