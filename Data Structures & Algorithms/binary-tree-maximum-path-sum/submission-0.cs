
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
     * APPROACH: Depth-First Search (DFS) + Global Maximum
     *
     * A path can start and end at ANY nodes in the tree.
     * Therefore, the maximum path does not necessarily
     * pass through the root.
     *
     * At every node, calculate two things:
     *
     * 1. MAXIMUM PATH THROUGH THE CURRENT NODE:
     *    current.val + leftGain + rightGain
     *
     *    This path can use both branches because it is a
     *    complete path whose highest point is the current node.
     *    Use it to update the global maximum.
     *
     * 2. MAXIMUM GAIN RETURNED TO THE PARENT:
     *    current.val + max(leftGain, rightGain)
     *
     *    The parent can extend only ONE branch through this node.
     *    Returning both branches would create a fork, not a path.
     *
     * Negative child gains are ignored because adding a negative
     * value would reduce the path sum.
     *
     * TIME COMPLEXITY: O(N)
     * - Every node is visited exactly once.
     *
     * AUXILIARY SPACE: O(H)
     * - Recursive DFS uses O(H) call stack space.
     * - H is the height of the tree.
     * - Balanced tree: O(log N).
     * - Skewed tree: O(N).
     *
     * OUTPUT SPACE: O(1)
     * - Only one global maximum is maintained.
     */

    private int maxPathSum;

    public int MaxPathSum(TreeNode root)
    {
        // Initialize to the smallest possible integer.
        // This is important because a tree may contain
        // only negative values.
        maxPathSum = int.MinValue;

        // Calculate the maximum gain from each subtree.
        // The returned value is not necessarily the final answer;
        // maxPathSum tracks the best complete path anywhere in the tree.
        MaxGain(root);

        return maxPathSum;
    }

    private int MaxGain(TreeNode node)
    {
        // An empty subtree contributes zero to the path.
        if (node == null)
            return 0;

        // Recursively calculate the best gain from each child.
        // Math.Max(0, ...) ignores negative branches because
        // including a negative sum would make our path worse.
        int leftGain = Math.Max(0, MaxGain(node.left));
        int rightGain = Math.Max(0, MaxGain(node.right));

        // Consider a complete path passing through this node.
        // It can connect the left branch, current node and right branch.
        int pathThroughCurrent = node.val + leftGain + rightGain;

        // The maximum path can be located anywhere in the tree,
        // so update the global answer at every node.
        maxPathSum = Math.Max(maxPathSum, pathThroughCurrent);

        // Return only ONE branch to the parent.
        // A path cannot split into two branches and then continue upward.
        return node.val + Math.Max(leftGain, rightGain);
    }
}
