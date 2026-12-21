
using System;

public class Solution
{
    /*
     * PROBLEM: Max Area of Island (LeetCode 695)
     *
     * Given a 2D grid:
     *   1 = Land
     *   0 = Water
     *
     * An island is a group of horizontally or vertically
     * connected land cells.
     *
     * Return the area (number of land cells) of the
     * largest island.
     *
     * If there is no island, return 0.
     *
     * --------------------------------------------------
     * APPROACH: DEPTH-FIRST SEARCH (DFS)
     * --------------------------------------------------
     *
     * We treat every land cell as a node in an implicit graph.
     *
     * When we find an unvisited land cell:
     *
     * 1. Start DFS from that cell.
     * 2. Explore all connected land cells.
     * 3. Count how many land cells belong to that island.
     * 4. Compare the island area with our maximum area.
     *
     * IMPORTANT DIFFERENCE FROM NUMBER OF ISLANDS:
     *
     * Number of Islands:
     *     DFS returns void.
     *     We increment the island count by 1.
     *
     * Max Area of Island:
     *     DFS returns int.
     *     It returns the total number of connected land cells.
     *
     * --------------------------------------------------
     * TIME COMPLEXITY: O(R * C)
     * --------------------------------------------------
     *
     * R = number of rows.
     * C = number of columns.
     *
     * We scan every cell once.
     * Each land cell is visited at most once.
     * Each cell checks four directions, which is O(1).
     *
     * Total: O(R * C).
     *
     * --------------------------------------------------
     * SPACE COMPLEXITY: O(R * C)
     * --------------------------------------------------
     *
     * Visited matrix: O(R * C).
     *
     * Recursive call stack:
     * In the worst case, all cells form one island,
     * resulting in O(R * C) recursive calls.
     *
     * Total auxiliary space: O(R * C).
     */

    public int MaxAreaOfIsland(int[][] grid)
    {
        // Handle null or empty input.
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;

        // Tracks whether a cell has already been explored.
        bool[,] visited = new bool[rows, cols];

        // Stores the largest island area found so far.
        int maxArea = 0;

        // Four possible movement directions:
        // Up, Down, Left, Right.
        int[] rowDirections = { -1, 1, 0, 0 };
        int[] colDirections = { 0, 0, -1, 1 };

        // Scan every cell in the grid.
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                // Start DFS only when we find unvisited land.
                if (grid[row][col] == 1 && !visited[row, col])
                {
                    // DFS returns the total area of this island.
                    int currentArea = DFS(
                        row,
                        col,
                        grid,
                        visited,
                        rowDirections,
                        colDirections
                    );

                    // Keep the largest island area.
                    maxArea = Math.Max(maxArea, currentArea);
                }
            }
        }

        return maxArea;
    }

    /*
     * DFS RETURNS THE AREA OF THE CONNECTED ISLAND.
     *
     * Every valid land cell contributes 1.
     * Its four recursive calls return the areas of
     * the connected land cells reachable through each direction.
     *
     * Formula:
     *
     * Area = 1 + Up + Down + Left + Right
     *
     * Invalid positions, water, and visited cells
     * return 0 because they contribute no new land.
     */

    private int DFS(
        int row,
        int col,
        int[][] grid,
        bool[,] visited,
        int[] rowDirections,
        int[] colDirections)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        // BASE CASE 1:
        // Stop if the position is outside the grid.
        if (row < 0 || row >= rows ||
            col < 0 || col >= cols)
        {
            return 0;
        }

        // BASE CASE 2:
        // Water and already visited cells contribute no area.
        if (grid[row][col] == 0 || visited[row, col])
        {
            return 0;
        }

        // Mark this land cell visited BEFORE exploring
        // neighbours to prevent revisiting it through cycles.
        visited[row, col] = true;

        // The current land cell contributes 1 to the area.
        int area = 1;

        // Explore all four neighbouring cells.
        for (int direction = 0; direction < 4; direction++)
        {
            int nextRow = row + rowDirections[direction];
            int nextCol = col + colDirections[direction];

            // Add the area returned by each recursive call.
            area += DFS(
                nextRow,
                nextCol,
                grid,
                visited,
                rowDirections,
                colDirections
            );
        }

        // Return the total area discovered from this cell.
        return area;
    }
}
