
public class Solution
{
    public int LastStoneWeight(int[] stones)
    {
        // Create a Max Heap:
        // Larger stone weights receive higher priority.
        var maxHeap = new PriorityQueue<int, int>(
            Comparer<int>.Create((a, b) => b.CompareTo(a))
        );

        // Insert every stone into the Max Heap.
        foreach (int stone in stones)
        {
            maxHeap.Enqueue(stone, stone);
        }

        // Continue while at least two stones remain.
        while (maxHeap.Count > 1)
        {
            // Remove the two heaviest stones.
            int first = maxHeap.Dequeue();
            int second = maxHeap.Dequeue();

            // If their weights differ, the heavier
            // stone survives with the remaining weight.
            if (first != second)
            {
                int remainingWeight = first - second;
                maxHeap.Enqueue(remainingWeight, remainingWeight);
            }
        }

        // Return the last stone, or 0 if none remain.
        return maxHeap.Count == 0
            ? 0
            : maxHeap.Dequeue();
    }
}
