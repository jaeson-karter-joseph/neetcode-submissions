
public class Solution {
    public bool IsPalindrome(string s) {
        int left = 0;
        int right = s.Length - 1;
        while (left < right){
            if(!char.IsLetterOrDigit(s[left]) || !char.IsLetterOrDigit(s[right])){
                if(!char.IsLetterOrDigit(s[left])){
                    left++;
                }else{
                    right--;
                }
            }else{
                if(char.ToLower(s[left]) == char.ToLower(s[right])){
                    left++; 
                    right--;
                }else{
                    return false;
                }
            }
        }
        return true;
    }
}
