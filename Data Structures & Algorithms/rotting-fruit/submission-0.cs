
using System;
using System.Collections.Generic;

public class Solution {
    /*
     * PROBLEM: Rotting Oranges (LeetCode 994)
     *
     * 0 = Empty cell
     * 1 = Fresh orange
     * 2 = Rotten orange
     *
     * Every minute, a rotten orange makes its four
     * adjacent fresh oranges rotten.
     *
     * Return the minimum minutes needed to rot all oranges.
     * Return -1 if some fresh oranges can never rot.
     *
     * ------------------------------------------------
     * APPROACH: MULTI-SOURCE BFS
     * ------------------------------------------------
     *
     * Normal BFS starts from one source.
     *
     * Multi-source BFS starts from ALL sources together.
     *
     * Here, every initially rotten orange is a source.
     *
     * ALGORITHM:
     *
     * 1. Scan the grid.
     * 2. Add every rotten orange to the queue.
     * 3. Count the total number of fresh oranges.
     * 4. Process the queue level by level.
     * 5. Each level represents one minute.
     * 6. When a fresh orange becomes rotten:
     *      - Change its value from 1 to 2.
     *      - Decrease fresh count.
     *      - Add its position to the queue.
     * 7. If fresh count is zero, return minutes.
     * 8. Otherwise return -1.
     *
     * WHY BFS?
     *
     * BFS explores positions in increasing distance
     * from the initial rotten oranges.
     *
     * Processing one level at a time models the
     * simultaneous spread of rot in each minute.
     *
     * ------------------------------------------------
     * TIME COMPLEXITY: O(R * C)
     * ------------------------------------------------
     *
     * R = number of rows.
     * C = number of columns.
     *
     * We scan every cell once.
     * Every fresh orange enters the queue at most once.
     *
     * Total: O(R * C).
     *
     * ------------------------------------------------
     * SPACE COMPLEXITY: O(R * C)
     * ------------------------------------------------
     *
     * In the worst case, the queue can contain
     * O(R * C) orange positions.
     *
     * The grid is modified in-place, so no visited
     * matrix is required.
     */

    public int OrangesRotting(int[][] grid) {
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;

        // Queue stores positions of rotten oranges.
        // Each position is represented by (row, col).
        Queue<(int row, int col)> queue = new();

        // Count how many fresh oranges remain.
        int freshCount = 0;

        // STEP 1: Find all initial rotten oranges
        // and count all fresh oranges.
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (grid[row][col] == 2) {
                    // Every rotten orange is a BFS source.
                    queue.Enqueue((row, col));
                } else if (grid[row][col] == 1) {
                    freshCount++;
                }
            }
        }

        // No fresh oranges exist.
        // Nothing needs to spread.
        if (freshCount == 0)
            return 0;

        // Four possible directions:
        // Up, Down, Left, Right.
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        int minutes = 0;

        // STEP 2: Start Multi-Source BFS.
        while (queue.Count > 0) {
            // Capture the number of oranges in this level.
            //
            // These are the oranges that were already
            // rotten at the beginning of this minute.
            int levelSize = queue.Count;

            // Tracks whether at least one orange rotted
            // during this minute.
            bool rottenThisMinute = false;

            // STEP 3: Process all oranges in this level.
            for (int i = 0; i < levelSize; i++) {
                var (row, col) = queue.Dequeue();

                // Explore all four neighbours.
                for (int direction = 0; direction < 4; direction++) {
                    int nextRow = row + dr[direction];
                    int nextCol = col + dc[direction];

                    // Ignore positions outside the grid.
                    if (nextRow < 0 || nextRow >= rows || nextCol < 0 || nextCol >= cols) {
                        continue;
                    }

                    // Only fresh oranges can become rotten.
                    if (grid[nextRow][nextCol] != 1)
                        continue;

                    // Make the fresh orange rotten.
                    //
                    // This also acts as our visited marker.
                    // It prevents the same orange from
                    // being added to the queue again.
                    grid[nextRow][nextCol] = 2;

                    freshCount--;

                    // Newly rotten orange spreads in
                    // the NEXT minute, not this level.
                    queue.Enqueue((nextRow, nextCol));

                    rottenThisMinute = true;
                }
            }

            // STEP 4: One complete level represents
            // one minute of spreading.
            //
            // Don't count an extra minute if no orange
            // actually became rotten.
            if (rottenThisMinute) {
                minutes++;
            }
        }

        // STEP 5: Check whether every fresh orange rotted.
        //
        // If freshCount is still greater than zero,
        // some oranges were unreachable.
        return freshCount == 0 ? minutes : -1;
    }
}
