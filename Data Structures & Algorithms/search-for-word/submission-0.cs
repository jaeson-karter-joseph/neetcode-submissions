
public class Solution
{
    public bool Exist(char[][] board, string word)
    {
        int rows = board.Length;
        int cols = board[0].Length;

        // Try every cell as a possible starting point.
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (Search(row, col, 0))
                {
                    return true;
                }
            }
        }

        return false;

        bool Search(int row, int col, int index)
        {
            // BASE CASE 1:
            // We matched every character in the word.
            if (index == word.Length)
            {
                return true;
            }

            // BASE CASE 2:
            // We moved outside the board.
            if (row < 0 || col < 0 ||
                row >= rows || col >= cols)
            {
                return false;
            }

            // BASE CASE 3:
            // The cell doesn't contain the letter we need,
            // or we have already used this cell in this path.
            if (board[row][col] == '#' ||
                board[row][col] != word[index])
            {
                return false;
            }

            // CHOOSE:
            // Save the original character and mark this cell
            // as visited so this path cannot use it again.
            char original = board[row][col];
            board[row][col] = '#';

            // EXPLORE:
            // Search for the next letter in all four directions.
            bool found =
                Search(row - 1, col, index + 1) || // Up
                Search(row + 1, col, index + 1) || // Down
                Search(row, col - 1, index + 1) || // Left
                Search(row, col + 1, index + 1);   // Right

            // UNDO:
            // Restore the cell so other paths can use it.
            board[row][col] = original;

            return found;
        }
    }
}

/*
Time Complexity:
O(R * C * 4 * 3^(L - 1))

R = number of rows
C = number of columns
L = length of the word

We can start from any of R*C cells.
From the starting cell, there are at most 4 directions.
After the first move, we cannot immediately return to the
previous cell, leaving at most 3 choices per step.

Space Complexity:
O(L) for the recursive call stack, because the path can
contain at most L characters.

We modify the board temporarily but restore every visited
cell before returning.
*/
