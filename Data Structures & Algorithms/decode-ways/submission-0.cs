public class Solution
{
    public int NumDecodings(string s)
    {
        int n = s.Length;

        // memo[i] stores the number of ways to decode
        // the string starting from index i.
        int[] memo = new int[n + 1];

        Array.Fill(memo, -1);

        return Dfs(0);

        int Dfs(int i)
        {
            // We successfully decoded the entire string.
            // This represents one complete valid decoding.
            if (i == n)
                return 1;

            // Zero cannot be decoded independently.
            if (s[i] == '0')
                return 0;

            // Reuse an already calculated result.
            if (memo[i] != -1)
                return memo[i];

            // Choice 1: Decode one digit.
            int ways = Dfs(i + 1);

            // Choice 2: Decode two digits, if valid.
            if (i + 1 < n)
            {
                int twoDigitNumber =
                    (s[i] - '0') * 10 + (s[i + 1] - '0');

                if (twoDigitNumber <= 26)
                {
                    ways += Dfs(i + 2);
                }
            }

            // Remember the answer for this index.
            memo[i] = ways;

            return ways;
        }
    }
}

/*
Time Complexity: O(n)
- Each index is calculated only once.
- Every index performs at most two decisions.

Space Complexity: O(n)
- Memoization array stores n states.
- Recursion call stack can also grow up to n.
*/