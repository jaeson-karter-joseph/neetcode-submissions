
/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution
{
    public bool IsSameTree(TreeNode p, TreeNode q)
    {
        // STEP 1: If both nodes are null, they match.
        // Both trees have an empty position here.
        if (p == null && q == null)
            return true;

        // STEP 2: If only one node is null, their structures differ.
        if (p == null || q == null)
            return false;

        // STEP 3: If both nodes exist but their values differ,
        // the trees cannot be identical.
        if (p.val != q.val)
            return false;

        // STEP 4: Compare the left subtrees of both trees.
        bool leftSame = IsSameTree(p.left, q.left);

        // If the left subtrees differ, no need to check the right.
        if (!leftSame)
            return false;

        // STEP 5: Compare the right subtrees of both trees.
        bool rightSame = IsSameTree(p.right, q.right);

        // Both left and right subtrees must match.
        return rightSame;
    }
}

/*
INTUITION:
Think of comparing two trees like comparing two documents
with the same structure.

At every position:
1. Both empty? They match.
2. Only one empty? They differ.
3. Different values? They differ.
4. Otherwise, compare their left and right children.

BASE CASE:
When both nodes are null, return true.
This stops recursion when we reach the end of a branch.

RECURSION:
Each call compares one pair of corresponding nodes.
The recursive calls continue until all corresponding
positions have been checked or a mismatch is found.

TIME COMPLEXITY: O(N)
We visit each corresponding node at most once.
N is the number of nodes in the smaller tree
when a mismatch may cause early termination.

SPACE COMPLEXITY: O(H)
The recursive call stack can grow to the height of the tree.
H is the maximum height of the two trees.

Worst case:
- Balanced tree: O(log N) stack space.
- Skewed tree: O(N) stack space.
*/
