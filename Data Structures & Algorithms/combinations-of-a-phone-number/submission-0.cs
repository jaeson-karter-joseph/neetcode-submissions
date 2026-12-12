
public class Solution
{
    public List<string> LetterCombinations(string digits)
    {
        // No digits means there are no combinations.
        if (string.IsNullOrEmpty(digits))
            return new List<string>();

        // Each digit maps to a group of letters.
        string[] mapping =
        {
            "",     // 0
            "",     // 1
            "abc",  // 2
            "def",  // 3
            "ghi",  // 4
            "jkl",  // 5
            "mno",  // 6
            "pqrs", // 7
            "tuv",  // 8
            "wxyz"  // 9
        };

        var result = new List<string>();

        // Holds the combination currently being built.
        var current = new StringBuilder();

        Backtrack(0);

        return result;

        void Backtrack(int index)
        {
            // BASE CASE:
            // We have processed every digit.
            // Save the completed combination.
            if (index == digits.Length)
            {
                result.Add(current.ToString());
                return;
            }

            // Convert the current digit character into an integer.
            int digit = digits[index] - '0';

            // Get all letters associated with this digit.
            string letters = mapping[digit];

            // Try every available letter.
            foreach (char letter in letters)
            {
                // CHOOSE:
                // Add one letter to our current combination.
                current.Append(letter);

                // EXPLORE:
                // Move to the next digit.
                Backtrack(index + 1);

                // UNDO:
                // Remove the last letter before trying
                // another choice at this same digit.
                current.Remove(current.Length - 1, 1);
            }
        }
    }
}

/*
Time Complexity:
O(4^N * N)

N = number of input digits.

Each digit has at most 4 letters, so there can be
at most 4^N combinations.

Building and storing each completed string costs O(N).

Space Complexity:
O(N) auxiliary space for the recursion stack
and the current StringBuilder.

Output space is O(N * 4^N) in the worst case.
*/
