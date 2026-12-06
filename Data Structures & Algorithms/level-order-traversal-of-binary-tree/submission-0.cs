
/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val = 0) {
 *         this.val = val;
 *     }
 * }
 */
public class Solution {
    public List<List<int>> LevelOrder(TreeNode root) {
        // Stores the final answer: one list for each level.
        var result = new List<List<int>>();

        // An empty tree has no levels.
        if (root == null)
            return result;

        // BFS uses a queue to process nodes level by level.
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            // Capture how many nodes belong to this level.
            // Children added during this loop belong to the next level.
            int levelSize = queue.Count;

            var currentLevel = new List<int>();

            for (int i = 0; i < levelSize; i++) {
                // Remove the next node from the front of the queue.
                TreeNode current = queue.Dequeue();

                currentLevel.Add(current.val);

                // Add children so they can be processed in the next level.
                if (current.left != null)
                    queue.Enqueue(current.left);

                if (current.right != null)
                    queue.Enqueue(current.right);
            }

            // This level is complete. Add it to the answer.
            result.Add(currentLevel);
        }

        return result;
    }
}
