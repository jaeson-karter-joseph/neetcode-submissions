public class KthLargest
{
    private readonly PriorityQueue<int, int> minHeap;
    private readonly int k;

    public KthLargest(int k, int[] nums)
    {
        this.k = k;
        minHeap = new PriorityQueue<int, int>();

        // Keep only the K largest values from the initial numbers.
        foreach (int number in nums)
        {
            Add(number);
        }
    }

    public int Add(int val)
    {
        // Insert the new number into the Min Heap.
        minHeap.Enqueue(val, val);

        // If we have more than K numbers,
        // remove the smallest one.
        while (minHeap.Count > k)
        {
            minHeap.Dequeue();
        }

        // The smallest among the K largest numbers
        // is exactly the Kth largest number.
        return minHeap.Peek();
    }
}