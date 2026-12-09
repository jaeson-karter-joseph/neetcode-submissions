
public class Solution
{
    public List<List<int>> SubsetsWithDup(int[] nums)
    {
        // Sorting places duplicate numbers next to each other.
        // This makes it possible to identify and skip duplicate choices.
        Array.Sort(nums);

        var result = new List<List<int>>();
        var current = new List<int>();

        Backtrack(0);

        return result;

        void Backtrack(int startIndex)
        {
            // Every current path is a valid subset.
            // Save a COPY because current will keep changing.
            result.Add(new List<int>(current));

            // Try each available number as the next choice.
            for (int i = startIndex; i < nums.Length; i++)
            {
                // Skip a duplicate only when it is an alternative
                // choice at this same recursion level.
                //
                // i > startIndex ensures we do NOT skip duplicates
                // when they are chosen deeper in the recursion.
                if (i > startIndex && nums[i] == nums[i - 1])
                {
                    continue;
                }

                // CHOOSE: include this number.
                current.Add(nums[i]);

                // EXPLORE: move forward so each array position
                // is used at most once in a subset.
                Backtrack(i + 1);

                // UNDO: remove the last choice before trying
                // another alternative.
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}

/*
Time Complexity:
- Sorting: O(N log N).
- Backtracking: O(N * 2^N) in the worst case.
  There can be up to 2^N subsets, and copying each subset
  can take up to O(N).

Space Complexity:
- O(N) auxiliary space for the recursion stack and current subset.
- Output space is O(N * 2^N) in the worst case.
*/
