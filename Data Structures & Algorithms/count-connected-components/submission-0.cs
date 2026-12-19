
using System;
using System.Collections.Generic;

public class Solution
{
    public int CountComponents(int n, int[][] edges)
    {
        // STEP 1: Build the undirected adjacency list.
        //
        // Example:
        // Edge [0, 1] means node 0 connects to node 1
        // and node 1 connects back to node 0.

        List<int>[] graph = new List<int>[n];

        for (int i = 0; i < n; i++)
        {
            graph[i] = new List<int>();
        }

        foreach (int[] edge in edges)
        {
            int a = edge[0];
            int b = edge[1];

            graph[a].Add(b);
            graph[b].Add(a);
        }

        // STEP 2: Track visited nodes.
        //
        // false = not explored yet
        // true  = already explored

        bool[] visited = new bool[n];

        // STEP 3: Count independent connected components.
        int componentCount = 0;

        // IMPORTANT:
        // We cannot start DFS only from node 0.
        // The graph may contain completely disconnected groups.
        //
        // Therefore, inspect EVERY node.
        for (int node = 0; node < n; node++)
        {
            // If already visited, this node belongs
            // to a component we have already explored.
            if (visited[node])
                continue;

            // Found a new disconnected component!
            componentCount++;

            // Explore and mark every node belonging
            // to this newly discovered component.
            DFS(node, graph, visited);
        }

        return componentCount;
    }

    private void DFS(
        int node,
        List<int>[] graph,
        bool[] visited)
    {
        // Prevent revisiting nodes and infinite recursion.
        if (visited[node])
            return;

        // Mark this node before exploring neighbours.
        visited[node] = true;

        // Explore all directly connected neighbours.
        foreach (int neighbour in graph[node])
        {
            if (!visited[neighbour])
            {
                DFS(neighbour, graph, visited);
            }
        }
    }
}


// Complexity analysis
// Let:
// - V = number of vertices.
// - E = number of edges.
// Operation	Complexity
// Build adjacency list	O(V + E)
// Outer loop	O(V)
// All DFS traversals combined	O(V + E)
// Total time complexity:
// \[
// \boxed{O(V+E)}
// \]

// Auxiliary space complexity:
// \[
// \boxed{O(V)}
// \]

// This includes the visited array and recursion stack. The adjacency list itself requires O(V + E) storage.
