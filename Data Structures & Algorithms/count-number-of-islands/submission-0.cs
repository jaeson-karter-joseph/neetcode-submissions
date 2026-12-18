
public class Solution
{
    /*
     * PROBLEM: Number of Islands (LeetCode 200)
     *
     * Given a 2D grid:
     *   '1' represents land.
     *   '0' represents water.
     *
     * An island is a group of connected land cells.
     * Cells are connected only horizontally or vertically.
     * Diagonal connections do NOT count.
     *
     * Return the total number of separate islands.
     *
     * ---------------------------------------------------------
     * APPROACH: DEPTH-FIRST SEARCH (DFS)
     * ---------------------------------------------------------
     *
     * Think of the grid as an implicit graph:
     *
     *   - Every cell is a vertex (node).
     *   - Every land cell can connect to its four neighbours.
     *   - An island is a connected component in this graph.
     *
     * We use DFS to explore an entire connected component.
     *
     * ALGORITHM:
     *
     * 1. Visit every cell in the grid using two loops.
     *
     * 2. If the current cell is:
     *      - Land ('1')
     *      - Not visited before
     *
     *    We have discovered a completely new island.
     *
     * 3. Increment islandCount.
     *
     * 4. Start DFS from this cell.
     *    DFS explores every horizontally or vertically
     *    connected land cell and marks it as visited.
     *
     * 5. Continue scanning the grid.
     *    Already explored land cells are skipped.
     *
     * 6. Return islandCount after scanning the entire grid.
     *
     * IMPORTANT INTUITION:
     *
     * One DFS call explores ONE complete island.
     *
     * Therefore, we increment the island count only when
     * starting a new DFS traversal.
     *
     * ---------------------------------------------------------
     * TIME COMPLEXITY: O(R * C)
     * ---------------------------------------------------------
     *
     * R = number of rows.
     * C = number of columns.
     *
     * The outer loops examine every cell: O(R * C).
     *
     * DFS visits each land cell at most once because of
     * the visited array.
     *
     * Each cell checks exactly four possible directions,
     * which is constant work: O(4) = O(1).
     *
     * Therefore:
     * Total time = O(R * C).
     *
     * ---------------------------------------------------------
     * SPACE COMPLEXITY: O(R * C)
     * ---------------------------------------------------------
     *
     * 1. Visited matrix:
     *    Stores one Boolean value per grid cell.
     *    Space = O(R * C).
     *
     * 2. Recursive call stack:
     *    In the worst case, every cell belongs to one
     *    connected island. DFS may have up to R * C
     *    recursive calls active.
     *    Space = O(R * C).
     *
     * Total auxiliary space = O(R * C).
     *
     * ---------------------------------------------------------
     * IMPORTANT DFS RULE:
     * ---------------------------------------------------------
     *
     * Mark a cell visited BEFORE exploring its neighbours.
     *
     * Why?
     *
     * Consider a group of connected cells. A neighbouring
     * cell may eventually lead back to the current cell.
     * If we have not marked it visited, DFS can revisit it
     * and enter an infinite recursive cycle.
     *
     * Marking it first prevents revisiting the same cell.
     */

    public int NumIslands(char[][] grid)
    {
        // STEP 1: Handle an empty or null grid.
        // There cannot be any islands if no grid exists.
        if (grid == null || grid.Length == 0)
        {
            return 0;
        }

        int rows = grid.Length;
        int cols = grid[0].Length;

        // STEP 2: Create a visited matrix.
        //
        // visited[row, col] tells us whether we have already
        // explored this particular cell.
        //
        // Initially, all values are false.
        //
        // We use a separate matrix so that the original
        // input grid remains unchanged.
        bool[,] visited = new bool[rows, cols];

        // Stores the number of separate connected islands.
        int islandCount = 0;

        // STEP 3: Define the four possible movement directions.
        //
        // Direction    row change    col change
        // -------------------------------------
        // Up              -1             0
        // Down             1             0
        // Left             0            -1
        // Right            0             1
        //
        // Combining the arrays gives us the coordinates
        // of each neighbouring cell.
        int[] rowDirections = { -1, 1, 0, 0 };
        int[] colDirections = { 0, 0, -1, 1 };

        // STEP 4: Scan the entire grid.
        //
        // These loops ensure that even disconnected islands
        // are discovered, including islands far away from
        // the first cell.
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                // STEP 5: Check whether we have discovered
                // a new island.
                //
                // Both conditions must be true:
                //
                // 1. Current cell contains land ('1').
                // 2. Current cell has not been visited.
                //
                // If true, this is a new connected component.
                if (grid[row][col] == '1' &&
                    !visited[row, col])
                {
                    // Count this newly discovered island.
                    islandCount++;

                    // Explore the entire connected island.
                    //
                    // After DFS finishes, every land cell
                    // belonging to this island will be visited.
                    DFS(
                        row,
                        col,
                        grid,
                        visited,
                        rowDirections,
                        colDirections
                    );
                }
            }
        }

        // STEP 6: All cells have been examined.
        // Return the total number of connected components.
        return islandCount;
    }

    /*
     * DFS: Explore one complete connected island.
     *
     * Parameters:
     *
     * row, col:
     *     Coordinates of the cell currently being explored.
     *
     * grid:
     *     Original land/water information.
     *
     * visited:
     *     Tracks which cells have already been explored.
     *
     * rowDirections, colDirections:
     *     Define the four possible movement directions.
     *
     * HOW RECURSION WORKS:
     *
     * DFS explores one neighbour at a time.
     * It continues deeper until it reaches a cell that
     * cannot be explored, then returns to the previous call.
     *
     * This is the depth-first behaviour.
     */

    private void DFS(
        int row,
        int col,
        char[][] grid,
        bool[,] visited,
        int[] rowDirections,
        int[] colDirections)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        // BASE CASE 1: Boundary check.
        //
        // If the recursive call moves outside the grid,
        // there is no valid cell to explore.
        //
        // Example:
        // From row 0, moving up produces row -1.
        // We stop that recursive branch here.
        if (row < 0 || row >= rows ||
            col < 0 || col >= cols)
        {
            return;
        }

        // BASE CASE 2: Stop if:
        //
        // - The current cell is water ('0').
        // - The current cell was already explored.
        //
        // Water cannot belong to an island.
        // Visited land must not be processed again.
        if (grid[row][col] == '0' ||
            visited[row, col])
        {
            return;
        }

        // STEP 1: Mark the current land cell as visited.
        //
        // This MUST happen before recursive calls.
        //
        // It prevents DFS from repeatedly visiting the
        // same cell when neighbouring paths lead back here.
        visited[row, col] = true;

        // STEP 2: Explore all four neighbours.
        //
        // Each iteration represents one direction:
        // Up, Down, Left, Right.
        //
        // The recursive call will:
        // - Check whether the neighbour is valid.
        // - Check whether it is land.
        // - Check whether it is already visited.
        // - Explore it if all conditions are satisfied.
        //
        // DFS goes deeper until it cannot explore further.
        for (int direction = 0; direction < 4; direction++)
        {
            int nextRow = row + rowDirections[direction];
            int nextCol = col + colDirections[direction];

            DFS(
                nextRow,
                nextCol,
                grid,
                visited,
                rowDirections,
                colDirections
            );
        }

        // When all four recursive branches return,
        // this cell's exploration is complete.
        //
        // Control returns to the previous DFS call.
    }
}
