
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

public class Codec
{
    /*
     * APPROACH: Preorder DFS Serialization and Deserialization
     *
     * SERIALIZATION:
     * Convert the tree into a string using:
     * Root -> Left -> Right
     *
     * - Store each node's value.
     * - Store "#" whenever a child is null.
     *
     * Null markers are essential because they preserve
     * the exact shape of the original tree.
     *
     * DESERIALIZATION:
     * Read the serialized values in the same preorder sequence.
     *
     * - "#" means the current subtree is empty.
     * - Otherwise, create a node.
     * - Recursively reconstruct its left and right children.
     *
     * TIME COMPLEXITY:
     * - Serialize: O(N), because every node and null child is processed.
     * - Deserialize: O(N), because every serialized token is read once.
     *
     * SPACE COMPLEXITY:
     * - Serialize: O(N), for the output string and recursion stack.
     * - Deserialize: O(N), for the reconstructed tree and recursion stack.
     *
     * N = number of nodes in the tree.
     */

    // Serializes a binary tree into a string.
    public string Serialize(TreeNode root)
    {
        List<string> values = [];

        // Start preorder traversal to convert the tree into tokens.
        SerializeDfs(root, values);

        // Join all tokens using commas so they can be read separately.
        return string.Join(",", values);
    }

    private void SerializeDfs(TreeNode node, List<string> values)
    {
        // A null marker tells deserialization that this child is absent.
        if (node == null)
        {
            values.Add("#");
            return;
        }

        // Preorder: record the current node before its children.
        values.Add(node.val.ToString());

        // Serialize the complete left subtree.
        SerializeDfs(node.left, values);

        // Serialize the complete right subtree.
        SerializeDfs(node.right, values);
    }

    // Deserializes a string back into the original binary tree.
    public TreeNode Deserialize(string data)
    {
        // Split the serialized string into individual tokens.
        string[] values = data.Split(',');

        // Tracks which token must be read next.
        int index = 0;

        // Reconstruct the tree using the same preorder sequence.
        return DeserializeDfs(values, ref index);
    }

    private TreeNode DeserializeDfs(string[] values, ref int index)
    {
        // Read the next token and move the index forward.
        string value = values[index];
        index++;

        // "#" represents a missing node.
        if (value == "#")
            return null;

        // Create the current node from its serialized value.
        TreeNode node = new TreeNode(int.Parse(value));

        // The next tokens describe the complete left subtree.
        node.left = DeserializeDfs(values, ref index);

        // After the left subtree, the remaining tokens describe
        // the complete right subtree.
        node.right = DeserializeDfs(values, ref index);

        return node;
    }
}

/**
 * Your Codec object will be instantiated and called as such:
 *
 * Codec ser = new Codec();
 * Codec deser = new Codec();
 * TreeNode root = ser.deserialize(ser.serialize(root));
 */
