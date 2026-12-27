public class Solution
{
    /// <summary>
    /// LeetCode 198: House Robber
    /// Computes the maximum sum of non-adjacent elements in nums.
    /// Space-optimised 1-D DP: retains only the two previous optimal totals.
    /// </summary>
    public int Rob(int[] nums)
    {
        if (nums.Length == 0)
        {
            return 0;
        }

        if (nums.Length == 1)
        {
            return nums[0];
        }

        int prev2 = nums[0];                    // Best total up to house (i - 2)
        int prev1 = Math.Max(nums[0], nums[1]); // Best total up to house (i - 1)

        for (int i = 2; i < nums.Length; i++)
        {
            // Choice: skip current house (prev1) or rob it + best from two houses back (nums[i] + prev2)
            int current = Math.Max(prev1, nums[i] + prev2);

            // Slide the 2-slot window forward
            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }
}