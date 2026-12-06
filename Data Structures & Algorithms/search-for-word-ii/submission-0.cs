
public class Solution {
    private class TrieNode {
        // Each position represents one lowercase English letter.
        public TrieNode[] Children = new TrieNode[26];

        // Stores the complete word when a word ends here.
        // Null means no complete word ends at this node.
        public string Word = null;
    }

    private readonly int[] rowDirections = { -1, 1, 0, 0 };
    private readonly int[] colDirections = { 0, 0, -1, 1 };

    private char[][] board;
    private int rows;
    private int cols;

    private readonly List<string> result = new List<string>();

    public List<string> FindWords(char[][] board, string[] words) {
        this.board = board;
        rows = board.Length;
        cols = board[0].Length;

        result.Clear();

        // Step 1: Build a Trie containing all target words.
        TrieNode root = new TrieNode();

        foreach (string word in words) {
            Insert(root, word);
        }

        // Step 2: Start DFS from every board cell.
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                DFS(row, col, root);
            }
        }

        return result;
    }

    private void Insert(TrieNode root, string word) {
        TrieNode current = root;

        foreach (char character in word) {
            int index = character - 'a';

            if (current.Children[index] == null) {
                current.Children[index] = new TrieNode();
            }

            current = current.Children[index];
        }

        // Store the actual word at its final Trie node.
        current.Word = word;
    }

    private void DFS(int row, int col, TrieNode parent) {
        // 1. Check board boundaries.
        if (row < 0 || row >= rows || col < 0 || col >= cols) {
            return;
        }

        char character = board[row][col];

        // 2. IMPORTANT: Stop if this cell is already visited.
        // We must do this before converting the character to an index.
        if (character == '#') {
            return;
        }

        // 3. Find the matching character in the Trie.
        int index = character - 'a';

        TrieNode current = parent.Children[index];

        // No matching prefix exists. Stop exploring this path.
        if (current == null) {
            return;
        }

        // 4. Check whether a complete word ends here.
        if (current.Word != null) {
            result.Add(current.Word);

            // Prevent duplicate discoveries.
            current.Word = null;
        }

        // 5. Mark this cell as visited.
        board[row][col] = '#';

        // 6. Explore all four neighbours.
        for (int direction = 0; direction < 4; direction++) {
            int nextRow = row + rowDirections[direction];
            int nextCol = col + colDirections[direction];

            DFS(nextRow, nextCol, current);
        }

        // 7. Backtrack: restore the original character.
        board[row][col] = character;
    }
}

/*
 * COMPLEXITY ANALYSIS
 *
 * Let:
 * R = number of board rows.
 * C = number of board columns.
 * W = number of words.
 * S = total number of characters across all words.
 * L = maximum word length.
 *
 * Trie construction:
 * O(S) time.
 *
 * DFS:
 * Worst-case O(R * C * 3^L) time.
 * The first move has up to 4 choices; subsequent moves
 * have at most 3 because we cannot revisit the previous cell.
 * Trie pruning usually reduces the actual work significantly.
 *
 * Auxiliary space:
 * O(S) for the Trie.
 * O(L) recursion stack for DFS.
 * O(W * L) worst case for storing discovered words.
 *
 * The board is modified temporarily but restored after DFS.
 *
 * Assumption: Non-empty rectangular board and lowercase
 * English letters, as in the standard problem constraints.
 */
