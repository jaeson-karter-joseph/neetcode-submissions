
public class Solution
{
    public List<List<string>> Partition(string s)
    {
        var result = new List<List<string>>();
        var current = new List<string>();

        Backtrack(0);

        return result;

        void Backtrack(int startIndex)
        {
            // BASE CASE:
            // We have consumed the entire string.
            // Save a COPY of the current partition.
            if (startIndex == s.Length)
            {
                result.Add(new List<string>(current));
                return;
            }

            // Try every possible ending position
            // for the next substring.
            for (int end = startIndex; end < s.Length; end++)
            {
                // Extract a possible piece from the string.
                string piece = s.Substring(
                    startIndex,
                    end - startIndex + 1
                );

                // Only palindrome pieces are allowed.
                if (!IsPalindrome(piece))
                    continue;

                // CHOOSE:
                // Add this valid palindrome to our partition.
                current.Add(piece);

                // EXPLORE:
                // Continue building the partition from
                // the character immediately after this piece.
                Backtrack(end + 1);

                // UNDO:
                // Remove our choice before trying another piece.
                current.RemoveAt(current.Count - 1);
            }
        }

        bool IsPalindrome(string piece)
        {
            int left = 0;
            int right = piece.Length - 1;

            while (left < right)
            {
                if (piece[left] != piece[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
    }
}

/*
Time Complexity:
O(N * 2^N) as a commonly used upper bound.

There are at most 2^(N-1) ways to split a string
of length N. Checking and constructing substrings
adds up to O(N) work per partition in this implementation.

Space Complexity:
O(N) auxiliary space for the recursion stack and
the current partition, excluding the output.

Output space can be O(N * 2^N).
*/
