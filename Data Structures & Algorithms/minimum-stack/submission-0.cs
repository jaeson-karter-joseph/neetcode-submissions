public class MinStack {
    private Stack<int> stack = [];
    private Stack<int> minStack = [];
    public MinStack() {
        
    }
    
    public void Push(int val) {
        stack.Push(val);
        if (minStack.Count != 0){
            if(minStack.Peek() >= val){
                minStack.Push(val);
            }
        }else{
            minStack.Push(val);
        }
    }
    
    public void Pop() {
        int removed =  stack.Pop();
        if(minStack.Peek() == removed ){
            minStack.Pop();
        }
    }
    
    public int Top() {
        return stack.Peek();
    }
    
    public int GetMin() {
        return minStack.Peek();
    }
}
