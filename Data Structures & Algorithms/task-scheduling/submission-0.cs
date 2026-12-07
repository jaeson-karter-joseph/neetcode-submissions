
public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        // STEP 1: Count the frequency of each task.
        // There are only 26 uppercase English letters.
        int[] frequency = new int[26];

        foreach (char task in tasks) {
            frequency[task - 'A']++;
        }

        // STEP 2: Create a Max Heap of task frequencies.
        // The most frequent task should be scheduled first.
        var maxHeap = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));

        foreach (int count in frequency) {
            if (count > 0) {
                maxHeap.Enqueue(count, count);
            }
        }

        // STEP 3: Store tasks that are cooling down.
        // Each entry contains:
        // Item1 = remaining frequency
        // Item2 = time when the task becomes available.
        var cooldownQueue = new Queue<(int remaining, int availableAt)>();

        int time = 0;

        // Continue while there are tasks to execute
        // or tasks waiting for their cooldown to finish.
        while (maxHeap.Count > 0 || cooldownQueue.Count > 0) {
            time++;

            // STEP 4: Release tasks whose cooldown has finished.
            if (cooldownQueue.Count > 0 && cooldownQueue.Peek().availableAt <= time) {
                var task = cooldownQueue.Dequeue();

                maxHeap.Enqueue(task.remaining, task.remaining);
            }

            // STEP 5: Execute the most frequent available task.
            if (maxHeap.Count > 0) {
                int remaining = maxHeap.Dequeue();

                // One execution is completed.
                remaining--;

                // If executions remain, put the task into cooldown.
                if (remaining > 0) {
                    cooldownQueue.Enqueue((remaining, time + n + 1));
                }
            }

            // If no task is available, this interval is idle.
            // Time still increases, allowing cooldowns to finish.
        }

        return time;

        // Time Complexity: O(T log 26), where T is the
        // number of CPU intervals, including idle intervals.
        // Since there are only 26 possible task types,
        // this is effectively O(T).
        //
        // Space Complexity: O(26) = O(1).
        // The heap and cooldown queue hold at most 26 task types.
    }
}
