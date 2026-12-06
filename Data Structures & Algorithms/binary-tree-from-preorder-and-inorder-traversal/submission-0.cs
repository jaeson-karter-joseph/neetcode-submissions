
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
     * APPROACH: Recursive Tree Construction + HashMap
     *
     * PREORDER = Root -> Left -> Right
     * INORDER  = Left -> Root -> Right
     *
     * Key observations:
     *
     * 1. The first element in preorder is always the root.
     *
     * 2. Find that root in inorder:
     *    - Elements before it belong to the left subtree.
     *    - Elements after it belong to the right subtree.
     *
     * 3. Recursively repeat the same process for both subtrees.
     *
     * We use a dictionary to store each value's index in inorder.
     * This avoids repeatedly searching the inorder array.
     *
     * We maintain a preorderIndex because preorder gives us
     * the roots in the exact order in which they must be created.
     *
     * TIME COMPLEXITY: O(N)
     * - Every node is created exactly once.
     * - Dictionary lookups take O(1) average time.
     *
     * AUXILIARY SPACE: O(N)
     * - Dictionary stores N inorder positions.
     * - Recursive call stack uses O(H) space.
     *
     * TOTAL SPACE: O(N)
     * - Includes the dictionary and the newly constructed tree.
     *
     * Assumption: All node values are unique and both traversal
     * arrays represent the same valid binary tree.
     */

    public TreeNode BuildTree(int[] preorder, int[] inorder)
    {
        // Maps each node value to its index in inorder.
        // This lets us identify left and right subtree boundaries
        // in constant average time.
        Dictionary<int, int> inorderIndex = new Dictionary<int, int>();

        for (int i = 0; i < inorder.Length; i++)
        {
            inorderIndex[inorder[i]] = i;
        }

        // Tracks the next root to create from preorder.
        // Preorder always gives us Root -> Left -> Right.
        int preorderIndex = 0;

        return BuildSubtree(
            preorder,
            inorderIndex,
            ref preorderIndex,
            0,
            inorder.Length - 1
        );
    }

    private TreeNode BuildSubtree(
        int[] preorder,
        Dictionary<int, int> inorderIndex,
        ref int preorderPosition,
        int inorderLeft,
        int inorderRight)
    {
        // An empty inorder range means this subtree has no nodes.
        if (inorderLeft > inorderRight)
            return null;

        // The next preorder value is the root of this subtree.
        int rootValue = preorder[preorderPosition];
        preorderPosition++;

        // Create the current root node.
        TreeNode root = new TreeNode(rootValue);

        // Find the root's position in inorder.
        // Everything before this position belongs to the left subtree.
        // Everything after this position belongs to the right subtree.
        int rootInorderIndex = inorderIndex[rootValue];

        // Build the left subtree first because preorder visits
        // the root, then the entire left subtree, then the right.
        root.left = BuildSubtree(
            preorder,
            inorderIndex,
            ref preorderPosition,
            inorderLeft,
            rootInorderIndex - 1
        );

        // Once the left subtree is complete, the next preorder
        // values belong to the right subtree.
        root.right = BuildSubtree(
            preorder,
            inorderIndex,
            ref preorderPosition,
            rootInorderIndex + 1,
            inorderRight
        );

        // Return the completed subtree to its parent.
        return root;
    }
}
