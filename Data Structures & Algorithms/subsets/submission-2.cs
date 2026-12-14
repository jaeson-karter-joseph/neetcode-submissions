
public class Solution
{
    public List<List<int>> Subsets(int[] nums)
    {
        var result = new List<List<int>>();
        var current = new List<int>();

        Backtrack(0);

        return result;

        void Backtrack(int index)
        {
            // Base case:
            // We have considered every number.
            // The current combination is one complete subset.
            if (index == nums.Length)
            {
                result.Add(new List<int>(current));
                return;
            }

            // Choice 1: Include the current number.
            current.Add(nums[index]);

            // Explore the next number with this choice.
            Backtrack(index + 1);

            // Backtrack:
            // Undo the previous choice before exploring
            // the alternative branch.
            current.RemoveAt(current.Count - 1);

            // Choice 2: Skip the current number.
            Backtrack(index + 1);
        }
    }
}


// Complexity	    Value	        Why
// Time	O           (N × 2ᴺ)	    There are 2ᴺ subsets, and copying each can take up to O(N).
// Auxiliary space	O(N)	        Recursion depth and current subset.
// Output space	    O(N × 2ᴺ)	    We store all subsets.