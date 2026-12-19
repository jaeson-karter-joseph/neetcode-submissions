
using System.Collections.Generic;

public class Solution
{
    /*
     * PROBLEM: Walls and Gates (LeetCode 286)
     *
     * -1          = Wall
     *  0          = Gate
     * int.MaxValue = Empty room (infinity)
     *
     * Fill every empty room with its shortest distance
     * to the nearest gate.
     *
     * ------------------------------------------------
     * APPROACH: MULTI-SOURCE BFS
     * ------------------------------------------------
     *
     * Instead of running BFS separately from every room,
     * start BFS from ALL gates at the same time.
     *
     * Why?
     *
     * Every gate has distance 0.
     * Its empty neighbours have distance 1.
     * Their empty neighbours have distance 2.
     *
     * BFS explores in increasing distance order.
     * Therefore, the first time we reach an empty room,
     * we have found its shortest distance to a gate.
     *
     * ALGORITHM:
     *
     * 1. Scan the grid.
     * 2. Add every gate (value 0) to the queue.
     * 3. Process the queue level by level.
     * 4. For each room, explore four neighbours.
     * 5. Only visit an empty room (int.MaxValue).
     * 6. Set its distance to current distance + 1.
     * 7. Add it to the queue.
     *
     * Walls and already visited rooms are skipped.
     *
     * ------------------------------------------------
     * TIME COMPLEXITY: O(R * C)
     * ------------------------------------------------
     *
     * R = number of rows.
     * C = number of columns.
     *
     * Each room enters the queue at most once.
     * Each room checks at most four neighbours.
     *
     * Total: O(R * C).
     *
     * ------------------------------------------------
     * SPACE COMPLEXITY: O(R * C)
     * ------------------------------------------------
     *
     * In the worst case, the queue can contain
     * O(R * C) room positions.
     *
     * The grid itself is modified in-place.
     */

    public void islandsAndTreasure(int[][] rooms)
    {
        if (rooms == null || rooms.Length == 0)
            return;

        int rows = rooms.Length;
        int cols = rooms[0].Length;

        // Queue stores the positions of rooms to explore.
        Queue<(int row, int col)> queue = new();

        // STEP 1: Find every gate.
        //
        // All gates are starting points with distance 0.
        // Add all of them before starting BFS.
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (rooms[row][col] == 0)
                {
                    queue.Enqueue((row, col));
                }
            }
        }

        // Four directions:
        // Up, Down, Left, Right.
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        // STEP 2: Start Multi-Source BFS.
        while (queue.Count > 0)
        {
            // Get the next room.
            var (row, col) = queue.Dequeue();

            // Explore its four neighbours.
            for (int direction = 0; direction < 4; direction++)
            {
                int nextRow = row + dr[direction];
                int nextCol = col + dc[direction];

                // Ignore positions outside the grid.
                if (nextRow < 0 || nextRow >= rows ||
                    nextCol < 0 || nextCol >= cols)
                {
                    continue;
                }

                // Only visit empty rooms.
                //
                // Skip:
                // - Walls (-1)
                // - Gates (0)
                // - Rooms whose distance was already assigned.
                if (rooms[nextRow][nextCol] != int.MaxValue)
                {
                    continue;
                }

                // Current room already has its shortest distance.
                // The neighbour is one step farther away.
                rooms[nextRow][nextCol] = rooms[row][col] + 1;

                // Add this newly reached room to the queue.
                queue.Enqueue((nextRow, nextCol));
            }
        }
    }
}
