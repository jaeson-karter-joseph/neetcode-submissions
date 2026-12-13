
public class Solution
{
    public List<List<string>> SolveNQueens(int n)
    {
        var result = new List<List<string>>();

        // Initially, every position on the board is empty.
        char[,] board = new char[n, n];

        for (int row = 0; row < n; row++)
        {
            for (int col = 0; col < n; col++)
            {
                board[row, col] = '.';
            }
        }

        // Start placing queens from the first row.
        Backtrack(0);

        return result;

        void Backtrack(int row)
        {
            // BASE CASE:
            // We have successfully placed one queen
            // in every row.
            if (row == n)
            {
                var solution = new List<string>();

                // Convert the current board into strings.
                for (int r = 0; r < n; r++)
                {
                    var rowString = new StringBuilder();

                    for (int c = 0; c < n; c++)
                    {
                        rowString.Append(board[r, c]);
                    }

                    solution.Add(rowString.ToString());
                }

                // Save this complete board.
                result.Add(solution);
                return;
            }

            // Try placing a queen in every column of this row.
            for (int col = 0; col < n; col++)
            {
                // Reject positions attacked by an earlier queen.
                if (!IsSafe(row, col))
                    continue;

                // CHOOSE:
                // Place the queen in the current position.
                board[row, col] = 'Q';

                // EXPLORE:
                // Move to the next row.
                Backtrack(row + 1);

                // UNDO:
                // Remove the queen so we can try
                // another column in this row.
                board[row, col] = '.';
            }
        }

        bool IsSafe(int row, int col)
        {
            // CHECK 1: Same column.
            for (int r = row - 1; r >= 0; r--)
            {
                if (board[r, col] == 'Q')
                    return false;
            }

            // CHECK 2: Upper-left diagonal.
            for (int r = row - 1, c = col - 1;
                 r >= 0 && c >= 0;
                 r--, c--)
            {
                if (board[r, c] == 'Q')
                    return false;
            }

            // CHECK 3: Upper-right diagonal.
            for (int r = row - 1, c = col + 1;
                 r >= 0 && c < n;
                 r--, c++)
            {
                if (board[r, c] == 'Q')
                    return false;
            }

            // No attacking queen was found.
            return true;
        }
    }
}

/*
Time Complexity:
O(N! ) upper bound.

We place one queen per row. The number of available
columns decreases as queens are placed because no two
queens can share a column. Diagonal constraints prune
additional branches.

Space Complexity:
O(N^2) for the board.
O(N) recursion depth.
Output space is O(N * number of solutions).
*/
