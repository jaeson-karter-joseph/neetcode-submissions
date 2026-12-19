
using System;
using System.Collections.Generic;

public class Solution {
    /*
     * PROBLEM: Course Schedule (LeetCode 207)
     *
     * We are given:
     * - numCourses: total number of courses.
     * - prerequisites: prerequisite relationships.
     *
     * Each pair [course, prerequisite] means:
     *
     *     prerequisite -> course
     *
     * Return true if all courses can be completed.
     * Otherwise return false.
     *
     * ------------------------------------------------
     * APPROACH: DIRECTED GRAPH + DFS CYCLE DETECTION
     * ------------------------------------------------
     *
     * We build a directed adjacency list.
     *
     * Then we use three states:
     *
     * 0 = Unvisited
     * 1 = Visiting (currently in DFS path)
     * 2 = Visited (completely processed)
     *
     * IMPORTANT:
     *
     * If we encounter a node with state 1,
     * it means we found a back edge to the active
     * DFS path.
     *
     * Therefore, a directed cycle exists.
     *
     * If we encounter state 2, that node has already
     * been completely processed, so it is safe.
     *
     * ------------------------------------------------
     * TIME COMPLEXITY: O(V + E)
     * ------------------------------------------------
     *
     * V = number of courses.
     * E = number of prerequisite relationships.
     *
     * We visit each vertex at most once and inspect
     * each directed edge at most once.
     *
     * ------------------------------------------------
     * SPACE COMPLEXITY: O(V + E)
     * ------------------------------------------------
     *
     * Adjacency list: O(V + E)
     * State array: O(V)
     * Recursive DFS stack: O(V) worst case.
     */

    public bool CanFinish(int numCourses, int[][] prerequisites) {
        // STEP 1: Build the directed graph.
        List<int>[] graph = new List<int>[numCourses];

        for (int i = 0; i < numCourses; i++) {
            graph[i] = new List<int>();
        }

        // [course, prerequisite]
        //
        // Example [1, 0] means:
        // Course 0 must be completed before Course 1.
        //
        // So create edge: 0 -> 1
        foreach (int[] pair in prerequisites) {
            int course = pair[0];
            int prerequisite = pair[1];

            graph[prerequisite].Add(course);
        }

        // STEP 2: Create the state array.
        //
        // 0 = Unvisited
        // 1 = Currently visiting
        // 2 = Completely processed
        int[] state = new int[numCourses];

        // STEP 3: Check every course.
        //
        // The graph may be disconnected.
        // Therefore, starting DFS only from course 0
        // is not sufficient.
        for (int course = 0; course < numCourses; course++) {
            if (state[course] == 0) {
                // If DFS finds a cycle, we cannot
                // complete all courses.
                if (HasCycle(course, graph, state)) {
                    return false;
                }
            }
        }

        // No directed cycle was found.
        return true;
    }

    private bool HasCycle(int course, List<int>[] graph, int[] state) {
        // BASE CASE:
        //
        // State 1 means this node is already in
        // the current DFS path.
        //
        // Reaching it again means a cycle exists.
        if (state[course] == 1) {
            return true;
        }

        // State 2 means this node was fully processed.
        //
        // We don't need to explore it again.
        if (state[course] == 2) {
            return false;
        }

        // STEP 1:
        // Mark this course as currently being explored.
        state[course] = 1;

        // STEP 2:
        // Explore every course that depends on this one.
        foreach (int nextCourse in graph[course]) {
            if (HasCycle(nextCourse, graph, state)) {
                return true;
            }
        }

        // STEP 3:
        // All dependencies were explored successfully.
        //
        // Mark this course as completely processed.
        state[course] = 2;

        return false;
    }
}
