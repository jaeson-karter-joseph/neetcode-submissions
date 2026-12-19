
using System.Collections.Generic;

public class Solution
{
    /*
     * PROBLEM: Course Schedule II (LeetCode 210)
     *
     * Given:
     * - numCourses: total number of courses.
     * - prerequisites: pairs [course, prerequisite].
     *
     * Return a valid order to complete all courses.
     *
     * If it is impossible due to a circular dependency,
     * return an empty array.
     *
     * ------------------------------------------------
     * APPROACH: KAHN'S ALGORITHM (BFS)
     * ------------------------------------------------
     *
     * This is a topological sorting algorithm.
     *
     * First, calculate the indegree of every course.
     *
     * Indegree = number of incoming edges.
     *
     * A course with indegree 0 has no remaining
     * prerequisites, so it can be completed immediately.
     *
     * ALGORITHM:
     *
     * 1. Build the directed adjacency list.
     * 2. Calculate indegree for every course.
     * 3. Add all courses with indegree 0 to a queue.
     * 4. Remove a course from the queue.
     * 5. Add it to the result.
     * 6. Decrease indegree of its dependent courses.
     * 7. If a dependent course reaches indegree 0,
     *    add it to the queue.
     * 8. Repeat until the queue is empty.
     *
     * If result contains every course:
     *     Valid ordering exists.
     *
     * Otherwise:
     *     A directed cycle prevents completion.
     *
     * ------------------------------------------------
     * TIME COMPLEXITY: O(V + E)
     * ------------------------------------------------
     *
     * V = number of courses.
     * E = number of prerequisite relationships.
     *
     * Building the graph: O(V + E).
     * Processing each course: O(V).
     * Processing all dependency edges: O(E).
     *
     * Total: O(V + E).
     *
     * ------------------------------------------------
     * SPACE COMPLEXITY: O(V + E)
     * ------------------------------------------------
     *
     * Adjacency list: O(V + E).
     * Indegree array: O(V).
     * Queue: O(V).
     * Result array: O(V).
     *
     * Total: O(V + E).
     */

    public int[] FindOrder(
        int numCourses,
        int[][] prerequisites)
    {
        // STEP 1: Create the adjacency list.
        //
        // graph[A] contains all courses that depend on A.
        //
        // For prerequisite [1, 0]:
        // Course 0 must be completed before course 1.
        // Therefore, create edge 0 -> 1.

        List<int>[] graph = new List<int>[numCourses];

        for (int i = 0; i < numCourses; i++)
        {
            graph[i] = new List<int>();
        }

        // STEP 2: Create the indegree array.
        //
        // indegree[i] tells us how many prerequisites
        // course i still needs to complete.

        int[] indegree = new int[numCourses];

        foreach (int[] pair in prerequisites)
        {
            int course = pair[0];
            int prerequisite = pair[1];

            // Add dependency edge:
            // prerequisite -> course
            graph[prerequisite].Add(course);

            // Course has one more incoming dependency.
            indegree[course]++;
        }

        // STEP 3: Create a queue.
        //
        // Courses with indegree 0 have no prerequisites.
        // They can be completed immediately.

        Queue<int> queue = new Queue<int>();

        for (int course = 0; course < numCourses; course++)
        {
            if (indegree[course] == 0)
            {
                queue.Enqueue(course);
            }
        }

        // Stores the final course completion order.
        List<int> result = new List<int>();

        // STEP 4: Process courses using BFS.
        while (queue.Count > 0)
        {
            // Take a course whose prerequisites are complete.
            int currentCourse = queue.Dequeue();

            // Add it to our valid completion order.
            result.Add(currentCourse);

            // STEP 5: Remove its dependency edges.
            //
            // Every neighbour depends on currentCourse.
            // Completing currentCourse removes one
            // prerequisite from each neighbour.

            foreach (int nextCourse in graph[currentCourse])
            {
                // One prerequisite has now been completed.
                indegree[nextCourse]--;

                // If no prerequisites remain,
                // this course can now be completed.
                if (indegree[nextCourse] == 0)
                {
                    queue.Enqueue(nextCourse);
                }
            }
        }

        // STEP 6: Detect whether a cycle exists.
        //
        // If we completed every course, the ordering is valid.
        //
        // If some courses remain, they still have dependencies
        // that could not be resolved because of a cycle.

        if (result.Count != numCourses)
        {
            return new int[0];
        }

        return result.ToArray();
    }
}
