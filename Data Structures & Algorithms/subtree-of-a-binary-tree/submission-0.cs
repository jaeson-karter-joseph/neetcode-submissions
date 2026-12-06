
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
    public bool IsSubtree(TreeNode root, TreeNode subRoot)
    {
        // STEP 1: An empty tree is considered a subtree
        // of every tree.
        if (subRoot == null)
            return true;

        // STEP 2: If the main tree is empty but subRoot
        // is not, there is nowhere to find it.
        if (root == null)
            return false;

        // STEP 3: Check whether the current node is the
        // starting point of an exact matching subtree.
        if (IsSameTree(root, subRoot))
            return true;

        // STEP 4: If the current subtree does not match,
        // search the left and right subtrees.
        //
        // If either side finds a match, return true.
        return IsSubtree(root.left, subRoot) ||
               IsSubtree(root.right, subRoot);
    }

    private bool IsSameTree(TreeNode p, TreeNode q)
    {
        // Both positions are empty: they match.
        if (p == null && q == null)
            return true;

        // Only one position is empty: structures differ.
        if (p == null || q == null)
            return false;

        // Values must match.
        if (p.val != q.val)
            return false;

        // Both left and right subtrees must match.
        return IsSameTree(p.left, q.left) &&
               IsSameTree(p.right, q.right);
    }
}

/*
INTUITION:
Think of searching for a smaller tree inside a bigger tree.

At every node in the main tree:
1. Try treating this node as the root of the matching subtree.
2. Compare the entire subtree using IsSameTree().
3. If it does not match, continue searching left and right.

WHY REUSE IsSameTree?
Finding a node with the same value is not enough.
Its entire structure and all descendant values must match.

WHY USE ||?
The subtree only needs to exist in one location.
If the left side finds it, there is no need to search right.

BASE CASES:
- subRoot == null: an empty tree is a subtree.
- root == null: a non-empty subtree cannot be found.

TIME COMPLEXITY: O(N * M)
N = number of nodes in the main tree.
M = number of nodes in subRoot.

We may check up to M nodes at each of the N nodes
in the main tree.

SPACE COMPLEXITY: O(H + K)
H = height of the main tree (search recursion).
K = height of subRoot (tree comparison recursion).

The space complexity accounts for the nested recursive
call stacks. In the worst case, this is O(N + M).
*/
