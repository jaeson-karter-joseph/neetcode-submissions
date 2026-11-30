public class Solution {
    public string MinWindow(string s, string t) {
        if (t.Length > s.Length)
            return "";

        Dictionary<char, int> need = new();

        foreach (char c in t) {
            if (!need.ContainsKey(c))
                need[c] = 0;

            need[c]++;
        }

        Dictionary<char, int> window = new();

        int left = 0;
        int formed = 0;
        int required = need.Count;

        int minLength = int.MaxValue;
        int start = 0;

        for (int right = 0; right < s.Length; right++) {
            char c = s[right];

            if (!window.ContainsKey(c))
                window[c] = 0;

            window[c]++;

            if (need.ContainsKey(c) && window[c] == need[c]) {
                formed++;
            }

            while (formed == required) {
                int windowLength = right - left + 1;

                if (windowLength < minLength) {
                    minLength = windowLength;
                    start = left;
                }

                char leftChar = s[left];
                window[leftChar]--;

                if (need.ContainsKey(leftChar) && window[leftChar] < need[leftChar]) {
                    formed--;
                }

                left++;
            }
        }

        return minLength == int.MaxValue ? "" : s.Substring(start, minLength);
    }
}
