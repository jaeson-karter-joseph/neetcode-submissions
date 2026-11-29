public class Solution {
    public int LargestRectangleArea(int[] heights) {
        int maxArea = 0;
        Stack<int> stack = [];
        for(int i = 0; i<= heights.Length; i++){
            int currentHeight = i == heights.Length ? 0 : heights[i];
            while(stack.Count > 0 && currentHeight < heights[stack.Peek()]){
                int poppedIndex = stack.Pop();
                int height = heights[poppedIndex];

                int width = stack.Count == 0 ? i : i - stack.Peek() - 1;
                int area = width * height;
                maxArea = Math.Max(maxArea, area);
            }
            stack.Push(i);
        }
        return maxArea;
        
    }
}
