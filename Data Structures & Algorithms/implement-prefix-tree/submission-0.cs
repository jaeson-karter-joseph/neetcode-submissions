
public class PrefixTree
{
    // Each node represents one character in a word.
    private class TrieNode
    {
        // One possible connection for each lowercase English letter.
        public TrieNode[] Children = new TrieNode[26];

        // True if a complete word ends at this node.
        public bool IsEndOfWord = false;
    }

    // Starting point of the Trie. It does not represent a character.
    private readonly TrieNode root;

    public PrefixTree()
    {
        root = new TrieNode();
    }

    // Inserts a word by following or creating its character path.
    public void Insert(string word)
    {
        TrieNode current = root;

        foreach (char character in word)
        {
            int index = character - 'a';

            // Reuse an existing node when the prefix is shared.
            if (current.Children[index] == null)
            {
                current.Children[index] = new TrieNode();
            }

            current = current.Children[index];
        }

        // Mark the final node as the end of a complete word.
        current.IsEndOfWord = true;
    }

    // Returns true only if the complete word was inserted.
    public bool Search(string word)
    {
        TrieNode current = root;

        foreach (char character in word)
        {
            int index = character - 'a';

            if (current.Children[index] == null)
            {
                return false;
            }

            current = current.Children[index];
        }

        return current.IsEndOfWord;
    }

    // Returns true if the complete prefix path exists.
    public bool StartsWith(string prefix)
    {
        TrieNode current = root;

        foreach (char character in prefix)
        {
            int index = character - 'a';

            if (current.Children[index] == null)
            {
                return false;
            }

            current = current.Children[index];
        }

        return true;
    }

    /*
     * Complexity:
     * Let L = length of the input word or prefix.
     *
     * Insert:     O(L) time
     * Search:     O(L) time
     * StartsWith: O(L) time
     *
     * Space:
     * O(26 * N) = O(N) node storage, where N is the
     * number of Trie nodes. Each node has 26 child references.
     *
     * Assumption: Input contains lowercase English letters (a-z).
     */
}
