
using System;
using System.Collections.Generic;

public class Solution
{
    public bool ValidTree(int n, int[][] edges)
    {
        // RULE 1:
        // A tree with n nodes must have exactly n - 1 edges.
        //
        // If this condition fails, we already know
        // that the graph cannot be a valid tree.
        if (edges.Length != n - 1)
            return false;

        // Build an undirected adjacency list.
        // Every edge [a, b] means:
        // a is connected to b AND b is connected to a.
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

        // Track which nodes DFS has visited.
        bool[] visited = new bool[n];

        // Start DFS from node 0.
        DFS(0, graph, visited);

        // Count the nodes reached from node 0.
        int visitedCount = 0;

        for (int i = 0; i < n; i++)
        {
            if (visited[i])
            {
                visitedCount++;
            }
        }

        // RULE 2:
        // Every node must be reachable from node 0.
        //
        // Because we already verified n - 1 edges,
        // full connectivity also guarantees no cycles.
        return visitedCount == n;
    }

    private void DFS(
        int node,
        List<int>[] graph,
        bool[] visited)
    {
        // Never process the same node twice.
        if (visited[node])
            return;

        // Mark BEFORE exploring neighbours.
        // This prevents infinite recursion in an undirected graph.
        visited[node] = true;

        // Explore every neighbour.
        foreach (int neighbour in graph[node])
        {
            if (!visited[neighbour])
            {
                DFS(neighbour, graph, visited);
            }
        }
    }
}



// Complexity
// Let V be the number of nodes and E the number of edges.
// Operation	Complexity
// Edge count check	O(1)
// Build adjacency list	O(V + E)
// DFS traversal	O(V + E)
// Count visited nodes	O(V)
// Total time: \(O(V+E)\)

// Auxiliary space: \(O(V+E)\) including adjacency list and DFS visited/recursion storage.
