public class Solution {
    public int Trap(int[] heights) {
        int left = 0;
        int right = heights.Length - 1;
        int leftMax = 0;
        int rightMax = 0;
        int totalWater = 0;
        while (left < right) {
            if (heights[left] < heights[right]) {
                leftMax = Math.Max(leftMax, heights[left]);
                totalWater += leftMax - heights[left];
                left++;
            } else {
                rightMax = Math.Max(rightMax, heights[right]);
                totalWater += rightMax - heights[right];
                right--;
            }
        }
        return totalWater;
    }
}
