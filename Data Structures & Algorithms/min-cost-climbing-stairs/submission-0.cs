public class Solution
{
    /// <summary>
    /// LeetCode 746: Min Cost Climbing Stairs
    /// Computes the minimum cost to reach past the last stair using 1- or 2-step jumps.
    /// Space-optimised 1-D DP: retains only the previous two stair totals.
    /// </summary>
    public int MinCostClimbingStairs(int[] cost)
    {
        int prev2 = cost[0]; // Min cost to step onto and pay for (i - 2)
        int prev1 = cost[1]; // Min cost to step onto and pay for (i - 1)

        for (int i = 2; i < cost.Length; i++)
        {
            // Pay cost[i] after arriving from whichever of the previous two stairs is cheaper
            int current = cost[i] + Math.Min(prev1, prev2);

            // Slide the 2-slot window one step forward
            prev2 = prev1;
            prev1 = current;
        }

        // Either of the last two stairs can step directly past the top
        return Math.Min(prev1, prev2);
    }
}