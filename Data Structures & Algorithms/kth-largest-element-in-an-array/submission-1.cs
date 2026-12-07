
public class Solution
{
    public int FindKthLargest(int[] nums, int k)
    {
        // We need the K largest elements.
        // Use a Min Heap of size K.
        //
        // The smallest among these K elements
        // will be the Kth largest overall.
        var minHeap = new PriorityQueue<int, int>();

        foreach (int number in nums)
        {
            // Insert the current number.
            minHeap.Enqueue(number, number);

            // Keep only the K largest numbers.
            // If the heap exceeds K, remove its smallest value.
            if (minHeap.Count > k)
            {
                minHeap.Dequeue();
            }
        }

        // The root is the smallest among the K largest values.
        // Therefore, it is the Kth largest element.
        return minHeap.Peek();

        // Time Complexity: O(N log K)
        // We process N numbers.
        // Each insertion/removal costs O(log K).
        //
        // Space Complexity: O(K)
        // The heap never stores more than K elements.
    }
}
