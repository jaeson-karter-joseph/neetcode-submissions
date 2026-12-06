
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
    /*
     * APPROACH: DFS with Minimum and Maximum Bounds
     *
     * A valid BST requires every node to follow the ordering
     * rules of ALL its ancestors, not just its direct parent.
     *
     * We solve this by passing an allowed range to every node:
     *
     * - A node must be strictly greater than its minimum bound.
     * - A node must be strictly smaller than its maximum bound.
     *
     * When moving to the left child:
     * - The current node becomes the new maximum.
     *
     * When moving to the right child:
     * - The current node becomes the new minimum.
     *
     * If any node falls outside its allowed range, the tree
     * is not a valid BST.
     *
     * We use long instead of int for the bounds because a valid
     * BST may contain int.MinValue and int.MaxValue.
     *
     * TIME COMPLEXITY: O(N)
     * - Every node is visited at most once.
     *
     * AUXILIARY SPACE: O(H)
     * - Recursive calls use O(H) stack space.
     * - H is the height of the tree.
     * - Balanced tree: O(log N).
     * - Skewed tree: O(N).
     *
     * OUTPUT SPACE: O(1)
     * - The method returns only a boolean.
     */

    public bool IsValidBST(TreeNode root)
    {
        // The root has no restrictions from ancestors,
        // so initially its allowed range is the full long range.
        return Validate(root, long.MinValue, long.MaxValue);
    }

    private bool Validate(TreeNode node, long min, long max)
    {
        // An empty subtree does not violate BST rules.
        if (node == null)
            return true;

        // Every node must be strictly inside its allowed range.
        // Equality is not allowed because BST values must be unique.
        if (node.val <= min || node.val >= max)
            return false;

        // All nodes in the left subtree must be smaller
        // than the current node, so update the maximum bound.
        bool isLeftValid = Validate(node.left, min, node.val);

        // All nodes in the right subtree must be greater
        // than the current node, so update the minimum bound.
        bool isRightValid = Validate(node.right, node.val, max);

        // Both subtrees must satisfy their respective ranges.
        return isLeftValid && isRightValid;
    }
}
