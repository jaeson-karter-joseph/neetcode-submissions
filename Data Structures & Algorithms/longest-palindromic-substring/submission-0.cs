public class Solution
{
    /// <summary>
    /// LeetCode 5: Longest Palindromic Substring
    /// Expands outward from every odd and even center to find the longest palindrome.
    /// </summary>
    public string LongestPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }

        int bestStart = 0;
        int bestLength = 1;

        for (int center = 0; center < s.Length; center++)
        {
            // Odd-length palindromes (single-character center)
            ExpandFromCenter(s, center, center, ref bestStart, ref bestLength);

            // Even-length palindromes (gap between two characters)
            ExpandFromCenter(s, center, center + 1, ref bestStart, ref bestLength);
        }

        return s.Substring(bestStart, bestLength);
    }

    private static void ExpandFromCenter(
        string s,
        int left,
        int right,
        ref int bestStart,
        ref int bestLength)
    {
        while (left >= 0 && right < s.Length && s[left] == s[right])
        {
            int currentLength = right - left + 1;
            if (currentLength > bestLength)
            {
                bestStart = left;
                bestLength = currentLength;
            }

            left--;
            right++;
        }
    }
}