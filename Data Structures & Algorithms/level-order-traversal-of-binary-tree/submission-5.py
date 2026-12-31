# Definition for a binary tree node.
# class TreeNode:
#     def __init__(self, val=0, left=None, right=None):
#         self.val = val
#         self.left = left
#         self.right = right

class Solution:
    def levelOrder(self, root: Optional[TreeNode]) -> List[List[int]]:
        res = []
        if root is None:
            return res
        q = deque()
        q.append(root)

        while q:
            current_count = len(q)
            current_list = []

            for _ in range(current_count):
                current = q.popleft()

                current_list.append(current.val)

                if current.left is not None:
                    q.append(current.left)
                if current.right is not None:
                    q.append(current.right)
            res.append(current_list)
        return res