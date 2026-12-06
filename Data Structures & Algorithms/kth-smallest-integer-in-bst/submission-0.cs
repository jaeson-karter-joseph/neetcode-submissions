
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
     * APPROACH: Inorder DFS Traversal
     *
     * In a Binary Search Tree (BST), inorder traversal
     * (Left -> Root -> Right) visits nodes in ascending order.
     *
     * Therefore, the kth node visited during inorder traversal
     * is exactly the kth smallest element.
     *
     * We maintain a counter to track how many nodes have
     * been visited.
     *
     * Once the counter reaches k, we store the answer and
     * stop exploring further nodes.
     *
     * TIME COMPLEXITY:
     * - Average/best case: O(H + K), where H is tree height.
     * - Worst case: O(N), if we need to visit the entire tree.
     * - We stop early once the kth node is found.
     *
     * AUXILIARY SPACE: O(H)
     * - Recursive calls use stack space proportional to height.
     * - Balanced BST: O(log N).
     * - Skewed BST: O(N).
     *
     * OUTPUT SPACE: O(1)
     * - Only a counter and answer variable are maintained.
     */

    public int KthSmallest(TreeNode root, int k)
    {
        int count = 0;
        int answer = 0;

        Inorder(root, k, ref count, ref answer);

        return answer;
    }

    private void Inorder(
        TreeNode node,
        int k,
        ref int count,
        ref int answer)
    {
        // Stop if there is no node to process or
        // the kth smallest element has already been found.
        if (node == null || count >= k)
            return;

        // Step 1: Visit the left subtree first.
        // All its values are smaller than the current node.
        Inorder(node.left, k, ref count, ref answer);

        // If the kth element was found in the left subtree,
        // there is no reason to continue.
        if (count >= k)
            return;

        // Step 2: Visit the current node.
        // Inorder traversal guarantees ascending order.
        count++;

        // The current node is the kth smallest when
        // the number of visited nodes reaches k.
        if (count == k)
        {
            answer = node.val;
            return;
        }

        // Step 3: Visit the right subtree.
        // Its values are greater than the current node.
        Inorder(node.right, k, ref count, ref answer);
    }
}
