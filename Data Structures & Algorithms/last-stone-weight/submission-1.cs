
public class Solution
{
    public int LastStoneWeight(int[] stones)
    {
        // Create a Max Heap using a reverse comparer.
        // The largest stone receives the highest priority.
        var maxHeap = new PriorityQueue<int, int>(
            Comparer<int>.Create((a, b) => b.CompareTo(a))
        );

        // Insert every stone into the Max Heap.
        foreach (int stone in stones)
        {
            maxHeap.Enqueue(stone, stone);
        }

        // Keep smashing stones until fewer than two remain.
        while (maxHeap.Count > 1)
        {
            // Remove the two heaviest stones.
            int heaviest = maxHeap.Dequeue();
            int secondHeaviest = maxHeap.Dequeue();

            // If weights differ, the heavier stone survives
            // with the difference between their weights.
            if (heaviest != secondHeaviest)
            {
                int remainingWeight = heaviest - secondHeaviest;

                // Insert the surviving stone back into the heap.
                maxHeap.Enqueue(remainingWeight, remainingWeight);
            }
            // If weights are equal, both stones disappear.
        }

        // Return the last remaining stone.
        // If all stones disappeared, return 0.
        //
        // Time: O(N log N)
        // Each round performs at most two removals
        // and one insertion, each costing O(log N).
        //
        // Space: O(N)
        // The heap initially stores all N stones.
        return maxHeap.Count == 0
            ? 0
            : maxHeap.Dequeue();
    }
}
