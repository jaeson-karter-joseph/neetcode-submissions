
public class KthLargest
{
    private readonly PriorityQueue<int, int> minHeap;
    private readonly int k;

    public KthLargest(int k, int[] nums)
    {
        this.k = k;
        minHeap = new PriorityQueue<int, int>();

        // Add all initial numbers.
        // The Add method ensures that the heap
        // never contains more than K elements.
        foreach (int number in nums)
        {
            Add(number);
        }
    }

    public int Add(int val)
    {
        // Insert the new number into the Min Heap.
        minHeap.Enqueue(val, val);

        // Keep only the K largest numbers.
        // If there are K+1 numbers, the smallest
        // one cannot be among the K largest.
        while (minHeap.Count > k)
        {
            minHeap.Dequeue();
        }

        // The root is the smallest among the K largest.
        // Therefore, it is exactly the Kth largest number.
        //
        // Time: O(log K) per Add operation.
        // Space: O(K) for storing at most K elements.
        return minHeap.Peek();
    }
}
