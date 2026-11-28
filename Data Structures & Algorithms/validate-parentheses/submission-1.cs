public class Solution {
    public bool IsValid(string s) {
        Stack<char> stack = [];
        foreach(char ch in s){
            if (ch == '[' || ch =='(' || ch == '{'){
                stack.Push(ch);
            }else{
                if (stack.Count == 0){
                    return false;
                }
                char top = stack.Pop();
                if (ch == ']' && top != '[' || ch ==')' && top != '(' || ch == '}' && top != '{'){
                    return false;
                }
            }
        }
        return stack.Count == 0;
    }
}
