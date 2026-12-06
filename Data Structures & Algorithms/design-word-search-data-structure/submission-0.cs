
public class WordDictionary
{
    private class TrieNode
    {
        public TrieNode[] Children = new TrieNode[26];
        public bool IsEndOfWord = false;
    }

    private readonly TrieNode root;

    public WordDictionary()
    {
        root = new TrieNode();
    }

    // Insert a word into the Trie.
    public void AddWord(string word)
    {
        TrieNode current = root;

        foreach (char character in word)
        {
            int index = character - 'a';

            if (current.Children[index] == null)
            {
                current.Children[index] = new TrieNode();
            }

            current = current.Children[index];
        }

        current.IsEndOfWord = true;
    }

    public bool Search(string word)
    {
        return SearchFrom(root, word, 0);
    }

    // Recursively searches from the current Trie node.
    private bool SearchFrom(TrieNode node, string word, int index)
    {
        // We have processed every character.
        // The current node must mark the end of a word.
        if (index == word.Length)
        {
            return node.IsEndOfWord;
        }

        char character = word[index];

        // Wildcard: try every existing child.
        if (character == '.')
        {
            foreach (TrieNode child in node.Children)
            {
                if (child != null &&
                    SearchFrom(child, word, index + 1))
                {
                    return true;
                }
            }

            // No possible branch matched.
            return false;
        }

        // Normal character: follow only its matching child.
        int childIndex = character - 'a';

        TrieNode nextNode = node.Children[childIndex];

        if (nextNode == null)
        {
            return false;
        }

        return SearchFrom(nextNode, word, index + 1);
    }

    /*
     * Complexity:
     *
     * Let L = length of the word.
     *
     * AddWord:
     * O(L) time.
     *
     * Search:
     * O(L) when there are no wildcards.
     * O(26^W * L) worst-case, where W is the
     * number of wildcard positions.
     *
     * Space:
     * O(26 * N) for Trie nodes, where N is the
     * number of nodes.
     * O(L) worst-case recursion stack.
     *
     * Assumption: lowercase English letters and '.' wildcard.
     */
}
