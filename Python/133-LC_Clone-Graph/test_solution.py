import unittest
from typing import List
from typing import Optional
from solution import Solution

class SolutionTests(unittest.TestCase):

    def test1(self):
        sut = Solution()
        input = [[2,4],[1,3],[2,4],[1,3]]
        graph = self.build_graph(input)

    def build_graph(adj_list: List[List[int]]) -> Optional[Solution.Node]:
        if not adj_list:
            return None

        nodes = {}

        # First create all nodes
        for i in range(len(adj_list)):
            nodes[i + 1] = Solution.Node(i + 1)

        # Then assign neighbors
        for i, neighbors in enumerate(adj_list):
            nodes[i + 1].neighbors = [nodes[n] for n in neighbors]

        return nodes[1]  # Return the reference to the starting node


if __name__ == "__main__":
    unittest.main()