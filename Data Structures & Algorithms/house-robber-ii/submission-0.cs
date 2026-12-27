public class Solution
{
    /// <summary>
    /// LeetCode 213: House Robber II
    /// Houses form a circle so index 0 and index (n - 1) cannot both be robbed.
    /// Reduces the circular problem into two linear House Robber I subproblems.
    /// </summary>
    public int Rob(int[] nums)
    {
        int n = nums.Length;

        if (n == 0)
        {
            return 0;
        }

        // Single house has no circular conflict
        if (n == 1)
        {
            return nums[0];
        }

        // Case A: exclude the last house [0 .. n - 2]
        int excludeLast = RobLinear(nums, 0, n - 2);

        // Case B: exclude the first house [1 .. n - 1]
        int excludeFirst = RobLinear(nums, 1, n - 1);

        return Math.Max(excludeLast, excludeFirst);
    }

    /// <summary>
    /// Space-optimised House Robber I over the inclusive slice [start .. end].
    /// </summary>
    private int RobLinear(int[] nums, int start, int end)
    {
        int prev2 = 0; // Best total up to (i - 2)
        int prev1 = 0; // Best total up to (i - 1)

        for (int i = start; i <= end; i++)
        {
            int current = Math.Max(prev1, nums[i] + prev2);
            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }
}