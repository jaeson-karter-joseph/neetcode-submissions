
public class Solution
{
    public int[][] KClosest(int[][] points, int k)
    {
        // We need the K smallest distances.
        // Therefore, use a Max Heap of size K.
        //
        // The point with the largest distance among
        // our K candidates stays at the root.
        var maxHeap = new PriorityQueue<int[], int>(
            Comparer<int>.Create((a, b) => b.CompareTo(a))
        );

        foreach (int[] point in points)
        {
            int x = point[0];
            int y = point[1];

            // Calculate squared Euclidean distance.
            // No square root is needed because it does
            // not change the relative ordering of distances.
            int distanceSquared = x * x + y * y;

            // Insert the point with its distance as priority.
            maxHeap.Enqueue(point, distanceSquared);

            // Keep only the K closest points.
            // If we have K+1 points, remove the farthest one.
            if (maxHeap.Count > k)
            {
                maxHeap.Dequeue();
            }
        }

        // The heap now contains exactly the K closest points.
        // Convert the heap elements into the required result.
        var result = new int[k][];

        for (int i = 0; i < k; i++)
        {
            result[i] = maxHeap.Dequeue();
        }

        return result;

        // Time Complexity: O(N log K)
        // Each point is inserted into a heap of size at most K.
        // Each insertion/removal costs O(log K).
        //
        // Space Complexity: O(K)
        // The heap stores at most K points.
        // The returned result also contains K points.
    }
}
