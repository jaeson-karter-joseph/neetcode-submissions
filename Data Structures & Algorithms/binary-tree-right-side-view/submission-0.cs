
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
     * APPROACH: Breadth-First Search (BFS)
     *
     * We want the rightmost visible node at every level.
     *
     * Instead of processing nodes from left to right,
     * we enqueue the RIGHT child before the LEFT child.
     *
     * This guarantees that the first node dequeued at
     * each level is the rightmost available node.
     *
     * We capture the queue size at the beginning of each
     * level so we process only the nodes belonging to
     * that level, not their newly added children.
     *
     * TIME COMPLEXITY: O(N)
     * - Every node is enqueued and dequeued exactly once.
     * - N represents the total number of nodes.
     *
     * SPACE COMPLEXITY: O(N)
     * - The queue can contain up to O(N) nodes in a level
     *   for a wide binary tree.
     * - The result stores at most one value per level.
     *
     * N = number of nodes in the tree.
     */

    public List<int> RightSideView(TreeNode root)
    {
        List<int> result = [];

        // An empty tree has no nodes visible from the right.
        if (root == null)
            return result;

        // Queue stores nodes waiting to be processed.
        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            // Capture the number of nodes at the current level.
            // Newly enqueued children will belong to the next level.
            int levelSize = queue.Count;

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode current = queue.Dequeue();

                // Because we enqueue right children first,
                // the first node processed at each level is
                // the rightmost visible node.
                if (i == 0)
                    result.Add(current.val);

                // Process the right subtree first.
                if (current.right != null)
                    queue.Enqueue(current.right);

                // Process the left subtree second.
                // This node may be visible if no node exists
                // further to the right at the next level.
                if (current.left != null)
                    queue.Enqueue(current.left);
            }
        }

        return result;
    }
}
