public class Solution
{
    /// <summary>
    /// LeetCode 647: Palindromic Substrings
    /// Counts all contiguous palindromic substrings by expanding around every odd and even center.
    /// </summary>
    public int CountSubstrings(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return 0;
        }

        int totalPalindromes = 0;

        for (int center = 0; center < s.Length; center++)
        {
            // Odd-length palindromes centered at a single character
            totalPalindromes += ExpandAndCount(s, center, center);

            // Even-length palindromes centered between two adjacent characters
            totalPalindromes += ExpandAndCount(s, center, center + 1);
        }

        return totalPalindromes;
    }

    private static int ExpandAndCount(string s, int left, int right)
    {
        int count = 0;

        while (left >= 0 && right < s.Length && s[left] == s[right])
        {
            count++;
            left--;
            right++;
        }

        return count;
    }
}