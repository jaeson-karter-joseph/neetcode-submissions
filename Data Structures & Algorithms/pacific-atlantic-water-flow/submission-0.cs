
using System;
using System.Collections.Generic;

public class Solution
{
    /*
     * PROBLEM: Pacific Atlantic Water Flow (LeetCode 417)
     *
     * Given a matrix of heights, return all cells from which
     * water can flow to BOTH Pacific and Atlantic oceans.
     *
     * Water flows from a cell to an adjacent cell if the
     * destination height is LESS THAN OR EQUAL TO the current
     * cell's height.
     *
     * PACIFIC:
     * Touches the TOP and LEFT boundaries.
     *
     * ATLANTIC:
     * Touches the BOTTOM and RIGHT boundaries.
     *
     * -------------------------------------------------------
     * KEY INSIGHT: REVERSE DFS
     * -------------------------------------------------------
     *
     * A direct approach would start DFS from every cell and
     * check whether it can reach both oceans.
     *
     * That repeats a lot of traversal work.
     *
     * Instead, reverse the direction:
     *
     * Normal water flow:
     *     Higher height -> Lower or equal height.
     *
     * Reverse DFS:
     *     Lower height -> Higher or equal height.
     *
     * Start DFS from the ocean boundaries and explore
     * all cells that could flow into those oceans.
     *
     * A cell that can be reached from BOTH ocean boundaries
     * in reverse traversal can flow to BOTH oceans normally.
     *
     * -------------------------------------------------------
     * ALGORITHM
     * -------------------------------------------------------
     *
     * 1. Create two visited matrices:
     *      pacificVisited
     *      atlanticVisited
     *
     * 2. Start DFS from every cell touching the Pacific:
     *      - First row
     *      - First column
     *
     * 3. Start DFS from every cell touching the Atlantic:
     *      - Last row
     *      - Last column
     *
     * 4. During reverse DFS, only move to a neighbouring
     *    cell whose height is >= the current cell's height.
     *
     * 5. Finally, find cells visited in BOTH matrices.
     *
     * 6. Return those coordinates.
     *
     * -------------------------------------------------------
     * TIME COMPLEXITY: O(R * C)
     * -------------------------------------------------------
     *
     * R = number of rows.
     * C = number of columns.
     *
     * Each cell is visited at most once in the Pacific DFS
     * and at most once in the Atlantic DFS.
     *
     * Each visit checks four neighbours.
     *
     * Therefore total time = O(R * C).
     *
     * -------------------------------------------------------
     * SPACE COMPLEXITY: O(R * C)
     * -------------------------------------------------------
     *
     * Two visited matrices:
     *     O(R * C) + O(R * C).
     *
     * Recursive call stack:
     *     O(R * C) in the worst case.
     *
     * Result list can also contain O(R * C) coordinates.
     *
     * Total auxiliary space = O(R * C).
     */

    public List<List<int>> PacificAtlantic(int[][] heights)
    {
        // Handle null or empty matrix.
        if (heights == null || heights.Length == 0 ||
            heights[0].Length == 0)
        {
            return new List<List<int>>();
        }

        int rows = heights.Length;
        int cols = heights[0].Length;

        // Track cells that can reach the Pacific Ocean.
        bool[,] pacificVisited = new bool[rows, cols];

        // Track cells that can reach the Atlantic Ocean.
        bool[,] atlanticVisited = new bool[rows, cols];

        // Four movement directions:
        // Up, Down, Left, Right.
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        // --------------------------------------------------
        // STEP 1: Start DFS from PACIFIC boundaries.
        // --------------------------------------------------

        for (int col = 0; col < cols; col++)
        {
            // Every cell in the first row touches Pacific.
            DFS(0, col, heights, pacificVisited, dr, dc);

            // Every cell in the first column touches Pacific.
            DFS(col < rows ? col : 0, 0,
                heights, pacificVisited, dr, dc);
        }

        // --------------------------------------------------
        // STEP 2: Start DFS from ATLANTIC boundaries.
        // --------------------------------------------------

        for (int col = 0; col < cols; col++)
        {
            // Every cell in the last row touches Atlantic.
            DFS(rows - 1, col, heights, atlanticVisited, dr, dc);
        }

        for (int row = 0; row < rows; row++)
        {
            // Every cell in the last column touches Atlantic.
            DFS(row, cols - 1, heights, atlanticVisited, dr, dc);
        }

        // --------------------------------------------------
        // STEP 3: Find cells reachable from BOTH oceans.
        // --------------------------------------------------

        List<List<int>> result = new List<List<int>>();

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                // A cell belongs in the answer only when
                // it is reachable from both ocean boundaries.
                if (pacificVisited[row, col] &&
                    atlanticVisited[row, col])
                {
                    result.Add(new List<int> { row, col });
                }
            }
        }

        return result;
    }

    /*
     * REVERSE DFS
     *
     * Explore neighbouring cells that are at least as high
     * as the current cell.
     *
     * This is the reverse of normal water flow.
     */

    private void DFS(
        int row,
        int col,
        int[][] heights,
        bool[,] visited,
        int[] dr,
        int[] dc)
    {
        int rows = heights.Length;
        int cols = heights[0].Length;

        // BASE CASE 1:
        // Stop if outside the grid.
        if (row < 0 || row >= rows ||
            col < 0 || col >= cols)
        {
            return;
        }

        // BASE CASE 2:
        // Stop if this cell was already explored.
        if (visited[row, col])
        {
            return;
        }

        // Mark this cell visited before exploring neighbours.
        visited[row, col] = true;

        // Explore all four neighbouring cells.
        for (int direction = 0; direction < 4; direction++)
        {
            int nextRow = row + dr[direction];
            int nextCol = col + dc[direction];

            // Check whether the neighbour is inside the grid.
            if (nextRow < 0 || nextRow >= rows ||
                nextCol < 0 || nextCol >= cols)
            {
                continue;
            }

            // REVERSE FLOW CONDITION:
            //
            // We can move from the current cell to a neighbour
            // only if the neighbour is at least as high.
            //
            // This means that in normal water flow,
            // the neighbour could flow down to the current cell.
            if (heights[nextRow][nextCol] >= heights[row][col])
            {
                DFS(
                    nextRow,
                    nextCol,
                    heights,
                    visited,
                    dr,
                    dc
                );
            }
        }
    }
}
