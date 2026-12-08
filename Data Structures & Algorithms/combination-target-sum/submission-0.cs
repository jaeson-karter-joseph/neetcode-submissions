
public class Solution
{
    public List<List<int>> CombinationSum(
        int[] candidates,
        int target)
    {
        var result = new List<List<int>>();
        var current = new List<int>();

        Backtrack(0, target);

        return result;

        void Backtrack(int index, int remaining)
        {
            // Base case 1:
            // We have used numbers that add up exactly to target.
            // Save a COPY of the current combination.
            if (remaining == 0)
            {
                result.Add(new List<int>(current));
                return;
            }

            // Base case 2:
            // We exceeded the target.
            // This path cannot produce a valid combination.
            if (remaining < 0)
            {
                return;
            }

            // No more candidates to explore.
            if (index == candidates.Length)
            {
                return;
            }

            // Choice 1: Include the current candidate.
            current.Add(candidates[index]);

            // IMPORTANT:
            // Stay at the same index because we can reuse
            // the current candidate multiple times.
            Backtrack(index, remaining - candidates[index]);

            // Undo our choice before exploring another branch.
            current.RemoveAt(current.Count - 1);

            // Choice 2: Skip the current candidate.
            // Move forward so we don't generate duplicate
            // combinations in different orders.
            Backtrack(index + 1, remaining);
        }
    }
}

// Complexity analysis
// Let:
// - N = number of candidates.
// - T = target.
// - M = smallest candidate value.
// Complexity	Value
// Time	Exponential in the worst case; output generation also requires copying combinations.
// Auxiliary space	O(T/M) recursion depth, excluding output.
// Output space	Depends on the number and sizes of valid combinations.

// We cannot give a simple polynomial time bound because the number of possible combinations can grow exponentially.
