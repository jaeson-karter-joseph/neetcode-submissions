public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
        LinkedList<int> deque = [];
        List<int> result = [];

        for (int right = 0; right < nums.Length; right++) {
            if (deque.Count > 0 && deque.First!.Value <= right - k) {
                deque.RemoveFirst();
            }

            while (deque.Count > 0 && nums[deque.Last!.Value] < nums[right]) {
                deque.RemoveLast();
            }

            deque.AddLast(right);

            if (right >= k - 1) {
                result.Add(nums[deque.First!.Value]);
            }
        }

        return result.ToArray();
    }
}
