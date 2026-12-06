
/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int x) { val = x; }
 * }
 */
public class Solution {
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        // Start searching from the root.
        TreeNode current = root;

        while (current != null) {
            // Both target nodes are smaller.
            // Their LCA must be somewhere in the left subtree.
            if (p.val < current.val && q.val < current.val) {
                current = current.left;
            }
            // Both target nodes are greater.
            // Their LCA must be somewhere in the right subtree.
            else if (p.val > current.val && q.val > current.val) {
                current = current.right;
            } else {
                // The paths split here, or current is one of
                // the target nodes. This is the lowest common ancestor.
                return current;
            }
        }

        return null;
    }
}
