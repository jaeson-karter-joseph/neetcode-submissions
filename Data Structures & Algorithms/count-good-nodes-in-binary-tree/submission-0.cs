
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
     * APPROACH: Depth-First Search (DFS)
     *
     * A node is good if its value is greater than or equal
     * to every value encountered before it on the path
     * from the root.
     *
     * We carry maxSoFar through recursion. It represents
     * the largest value seen from the root to the current node.
     *
     * At each node:
     * 1. Compare its value with maxSoFar.
     * 2. Count it if current.val >= maxSoFar.
     * 3. Update maxSoFar for its children.
     * 4. Explore both subtrees.
     *
     * The root is always good because it has no ancestors.
     *
     * TIME COMPLEXITY: O(N)
     * - Every node is visited exactly once.
     *
     * AUXILIARY SPACE: O(H)
     * - Recursive DFS uses one stack frame per tree level.
     * - H is the height of the tree.
     * - Worst case for a skewed tree: O(N).
     * - Balanced tree: O(log N).
     *
     * OUTPUT SPACE: O(1)
     * - Only a single integer is returned.
     */

    public int GoodNodes(TreeNode root)
    {
        // An empty tree contains no good nodes.
        if (root == null)
            return 0;

        // Start DFS with the smallest possible maximum.
        // This ensures the root is always counted as good.
        return CountGoodNodes(root, int.MinValue);
    }

    private int CountGoodNodes(TreeNode node, int maxSoFar)
    {
        // Reaching a null child means there is no node to count.
        if (node == null)
            return 0;

        // A node is good if it is at least as large as
        // every ancestor on the current root-to-node path.
        int count = node.val >= maxSoFar ? 1 : 0;

        // Update the maximum before visiting the children.
        // Both children inherit the maximum from this path.
        int updatedMax = Math.Max(maxSoFar, node.val);

        // Recursively count good nodes in both subtrees.
        count += CountGoodNodes(node.left, updatedMax);
        count += CountGoodNodes(node.right, updatedMax);

        return count;
    }
}
