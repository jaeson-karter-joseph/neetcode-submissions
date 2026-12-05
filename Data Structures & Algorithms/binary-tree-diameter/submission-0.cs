/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public int DiameterOfBinaryTree(TreeNode root) {

        int diameter = 0;

        int Height(TreeNode node){
            if(node == null){
                return 0;
            }

            int leftHeight = Height(node.left);
            int rightHeight = Height(node.right);

            diameter = Math.Max(diameter, leftHeight + rightHeight);
            return 1 + Math.Max(leftHeight , rightHeight);

        }



        Height(root);
        return diameter;

        
    }
}
