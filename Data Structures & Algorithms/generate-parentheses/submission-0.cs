
public class Solution
{
    public List<string> GenerateParenthesis(int n)
    {
        var result = new List<string>();

        Backtrack("", 0, 0);

        return result;

        void Backtrack(string current, int open, int close)
        {
            // BASE CASE:
            // We have used all n opening and n closing brackets.
            // This means we have constructed one complete valid answer.
            if (current.Length == 2 * n)
            {
                result.Add(current);
                return;
            }

            // CHOICE 1: Add an opening bracket.
            // We can add '(' only if we still have opening brackets left.
            if (open < n)
            {
                Backtrack(current + "(", open + 1, close);
            }

            // CHOICE 2: Add a closing bracket.
            // We can add ')' only if there is an unmatched opening bracket.
            // This prevents invalid sequences such as '())'.
            if (close < open)
            {
                Backtrack(current + ")", open, close + 1);
            }
        }
    }
}

/*
Time Complexity:
- O(4^N / sqrt(N) * N), where N is the number of pairs.
- There are Catalan(N) valid combinations.
- Each completed string contains 2N characters, so copying
  and storing each answer costs O(N).

Space Complexity:
- O(N) recursion depth and current construction path,
  excluding the output list.
- Output space is O(N * Catalan(N)).
*/
