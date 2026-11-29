public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> window = [];
        int left = 0;
        int maxLength = 0;
        for (int right = 0; right < s.Length; right++) {
            while (window.Contains(s[right])) {
                window.Remove(s[left]);
                left++;
            }
            window.Add(s[right]);

            int currentLenght = window.Count;
            maxLength = Math.Max(currentLenght, maxLength);
        }
        return maxLength;
    }
}
