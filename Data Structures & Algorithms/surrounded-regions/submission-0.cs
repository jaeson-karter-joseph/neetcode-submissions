
using System;

public class Solution
{
    /*
     * PROBLEM: Surrounded Regions (LeetCode 130)
     *
     * Given a 2D board containing:
     *
     *     'O' = Open cell
     *     'X' = Blocked cell
     *
     * Capture all regions of 'O' that are completely
     * surrounded by 'X'.
     *
     * A region is connected horizontally and vertically.
     *
     * IMPORTANT:
     * Any 'O' connected to the boundary cannot be captured.
     *
     * ----------------------------------------------------
     * APPROACH: BOUNDARY DFS
     * ----------------------------------------------------
     *
     * Instead of finding every surrounded region directly,
     * we find all the regions that are SAFE.
     *
     * A region is safe if at least one of its cells
     * touches the boundary of the board.
     *
     * ALGORITHM:
     *
     * 1. Scan the first and last rows.
     * 2. Scan the first and last columns.
     * 3. Whenever we find an 'O', start DFS.
     * 4. DFS marks every connected 'O' as 'S'.
     *    'S' temporarily means SAFE.
     * 5. Scan the entire board:
     *      Remaining 'O' -> 'X' (surrounded).
     *      'S'            -> 'O' (safe).
     *
     * WHY DOES THIS WORK?
     *
     * Every boundary-connected O is safe.
     * Any O that was not reached by our boundary DFS
     * must belong to a completely surrounded region.
     *
     * ----------------------------------------------------
     * TIME COMPLEXITY: O(R * C)
     * ----------------------------------------------------
     *
     * R = number of rows.
     * C = number of columns.
     *
     * Boundary DFS visits each cell at most once.
     * The final conversion scans every cell once.
     *
     * Total time: O(R * C).
     *
     * ----------------------------------------------------
     * SPACE COMPLEXITY: O(R * C)
     * ----------------------------------------------------
     *
     * The board is modified directly, so no visited matrix
     * is required.
     *
     * However, recursive DFS can use O(R * C) call-stack
     * space in the worst case.
     *
     * Total auxiliary space: O(R * C).
     */

    public void Solve(char[][] board)
    {
        // STEP 1: Handle empty input.
        if (board == null || board.Length == 0)
            return;

        int rows = board.Length;
        int cols = board[0].Length;

        // A board with one row or one column has no
        // completely surrounded cells.
        //
        // Every cell is on the boundary.
        if (rows < 3 || cols < 3)
            return;

        // STEP 2: Define four movement directions.
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        // STEP 3: Explore the TOP and BOTTOM boundaries.

        for (int col = 0; col < cols; col++)
        {
            // Top boundary.
            if (board[0][col] == 'O')
            {
                DFS(0, col, board, dr, dc);
            }

            // Bottom boundary.
            if (board[rows - 1][col] == 'O')
            {
                DFS(rows - 1, col, board, dr, dc);
            }
        }

        // STEP 4: Explore the LEFT and RIGHT boundaries.

        for (int row = 0; row < rows; row++)
        {
            // Left boundary.
            if (board[row][0] == 'O')
            {
                DFS(row, 0, board, dr, dc);
            }

            // Right boundary.
            if (board[row][cols - 1] == 'O')
            {
                DFS(row, cols - 1, board, dr, dc);
            }
        }

        // STEP 5: Process every cell.

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (board[row][col] == 'O')
                {
                    // This O was never reached from a boundary.
                    // Therefore, it is surrounded.
                    board[row][col] = 'X';
                }
                else if (board[row][col] == 'S')
                {
                    // This O was connected to a boundary.
                    // Restore it to its original value.
                    board[row][col] = 'O';
                }
            }
        }
    }

    /*
     * DFS: Mark all boundary-connected O cells as SAFE.
     *
     * We use 'S' as a temporary marker.
     *
     * Once a cell becomes 'S', we know:
     * 1. It was originally an O.
     * 2. It is connected to a boundary O.
     * 3. It must survive the capture operation.
     */

    private void DFS(
        int row,
        int col,
        char[][] board,
        int[] dr,
        int[] dc)
    {
        int rows = board.Length;
        int cols = board[0].Length;

        // BASE CASE 1:
        // Stop if the position is outside the board.
        if (row < 0 || row >= rows ||
            col < 0 || col >= cols)
        {
            return;
        }

        // BASE CASE 2:
        // Stop if the current cell is not O.
        //
        // This includes:
        // - X cells, which are blocked.
        // - S cells, which are already marked safe.
        if (board[row][col] != 'O')
        {
            return;
        }

        // STEP 1:
        // Mark the current cell as safe.
        //
        // This also prevents DFS from revisiting this cell.
        board[row][col] = 'S';

        // STEP 2:
        // Explore all four connected neighbours.
        for (int direction = 0; direction < 4; direction++)
        {
            int nextRow = row + dr[direction];
            int nextCol = col + dc[direction];

            DFS(
                nextRow,
                nextCol,
                board,
                dr,
                dc
            );
        }
    }
}
