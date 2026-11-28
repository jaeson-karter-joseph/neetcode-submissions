public class Solution
{
    public int EvalRPN(string[] tokens)
    {
        Stack<int> stack = [];

        foreach (string token in tokens)
        {
            if (token == "+")
            {
                int b = stack.Pop();
                int a = stack.Pop();
                stack.Push(a + b);
            }
            else if (token == "-")
            {
                int b = stack.Pop();
                int a = stack.Pop();
                stack.Push(a - b);
            }
            else if (token == "*")
            {
                int b = stack.Pop();
                int a = stack.Pop();
                stack.Push(a * b);
            }
            else if (token == "/")
            {
                int b = stack.Pop();
                int a = stack.Pop();
                stack.Push(a / b);
            }
            else
            {
                stack.Push(int.Parse(token));
            }
        }

        return stack.Pop();
    }
}