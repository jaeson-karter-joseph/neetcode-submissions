public class Solution
{
    /// <summary>
    /// LeetCode 70: Climbing Stairs
    /// Returns the number of distinct ways to reach step n taking 1 or 2 steps at a time.
    /// Uses space-optimised 1-D Dynamic Programming (rolling two-variable window).
    /// </summary>
    public int ClimbStairs(int n)
    {
        // Base case: 1 way to stay at step 0 or reach step 1
        if (n <= 1)
        {
            return 1;
        }

        int prev2 = 1; // Ways to reach (step - 2); initialized to dp[0]
        int prev1 = 1; // Ways to reach (step - 1); initialized to dp[1]

        for (int step = 2; step <= n; step++)
        {
            // To land on `step`, the final move is either +1 from (step - 1) or +2 from (step - 2)
            int current = prev1 + prev2;

            // Slide the 2-slot window one position to the right
            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }
}