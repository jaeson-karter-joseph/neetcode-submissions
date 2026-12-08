
public class Solution
{
    public List<List<int>> Permute(int[] nums)
    {
        var result = new List<List<int>>();
        var current = new List<int>();

        // Tracks whether each number is already in current.
        var used = new bool[nums.Length];

        Backtrack();

        return result;

        void Backtrack()
        {
            // Base case:
            // If the current permutation contains every number,
            // we have found one complete arrangement.
            if (current.Count == nums.Length)
            {
                // Save a copy because current will change
                // as recursion explores other arrangements.
                result.Add(new List<int>(current));
                return;
            }

            // Try every number as the next position.
            for (int i = 0; i < nums.Length; i++)
            {
                // Never select a number that is already used.
                if (used[i])
                    continue;

                // CHOOSE:
                // Add this number to our current permutation.
                current.Add(nums[i]);
                used[i] = true;

                // EXPLORE:
                // Recursively fill the next position.
                Backtrack();

                // UNDO:
                // Remove the last selected number.
                // Make it available for another branch.
                current.RemoveAt(current.Count - 1);
                used[i] = false;
            }
        }
    }
}
