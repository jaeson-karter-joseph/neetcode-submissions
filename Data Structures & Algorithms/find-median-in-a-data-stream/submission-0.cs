
public class MedianFinder {
    // Left half:
    // Max Heap gives us the largest number in the smaller half.
    private readonly PriorityQueue<int, int> maxHeap;

    // Right half:
    // Min Heap gives us the smallest number in the larger half.
    private readonly PriorityQueue<int, int> minHeap;

    public MedianFinder() {
        // Reverse priority ordering to create a Max Heap.
        maxHeap = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));

        // Default PriorityQueue is a Min Heap.
        minHeap = new PriorityQueue<int, int>();
    }

    public void AddNum(int num) {
        // Step 1:
        // Add the number to the left Max Heap.
        maxHeap.Enqueue(num, num);

        // Step 2:
        // Move the largest number from the left half
        // into the right half.
        //
        // This guarantees that every number in the left
        // half is <= every number in the right half.
        int largestLeft = maxHeap.Dequeue();
        minHeap.Enqueue(largestLeft, largestLeft);

        // Step 3:
        // Keep the left heap at least as large as the
        // right heap, with a maximum size difference of 1.
        if (minHeap.Count > maxHeap.Count) {
            int smallestRight = minHeap.Dequeue();
            maxHeap.Enqueue(smallestRight, smallestRight);
        }
    }

    public double FindMedian() {
        // Odd number of elements:
        // The left heap contains one extra element.
        // Its root is the middle number.
        if (maxHeap.Count > minHeap.Count) {
            return maxHeap.Peek();
        }

        // Even number of elements:
        // Average the largest number in the left half
        // and the smallest number in the right half.
        return ((double)maxHeap.Peek() + minHeap.Peek()) / 2.0;
    }
}
