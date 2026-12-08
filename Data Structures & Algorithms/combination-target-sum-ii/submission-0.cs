
public class Solution
{
    public List<List<int>> CombinationSum2(
        int[] candidates,
        int target)
    {
        var result = new List<List<int>>();
        var current = new List<int>();

        // Sort so duplicate values become adjacent.
        Array.Sort(candidates);

        Backtrack(0, target);

        return result;

        void Backtrack(int startIndex, int remaining)
        {
            // We found a combination whose sum equals target.
            if (remaining == 0)
            {
                result.Add(new List<int>(current));
                return;
            }

            // Try each available candidate from startIndex.
            for (int i = startIndex; i < candidates.Length; i++)
            {
                // Skip duplicates at the SAME recursion level.
                // This avoids generating the same combination
                // through different choices.
                if (i > startIndex &&
                    candidates[i] == candidates[i - 1])
                {
                    continue;
                }

                // Because the array is sorted, if this number
                // is too large, every number after it will
                // also be too large.
                if (candidates[i] > remaining)
                {
                    break;
                }

                // CHOOSE:
                current.Add(candidates[i]);

                // EXPLORE:
                // Move to i + 1 because each array element
                // can only be used once.
                Backtrack(i + 1, remaining - candidates[i]);

                // UNDO:
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}
