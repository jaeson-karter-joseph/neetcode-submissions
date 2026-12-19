
using System;

public class Solution
{
    /*
     * PROBLEM: Redundant Connection (LeetCode 684)
     *
     * We are given an undirected graph that started
     * as a tree. One extra edge was added.
     *
     * Find the edge that creates a cycle.
     *
     * ------------------------------------------------
     * APPROACH: UNION-FIND / DISJOINT SET UNION
     * ------------------------------------------------
     *
     * Initially, every node belongs to its own group.
     *
     * For every edge [a, b]:
     *
     * 1. Find the root of a.
     * 2. Find the root of b.
     *
     * If both roots are equal:
     *     They are already connected.
     *     Adding this edge creates a cycle.
     *
     * If roots are different:
     *     Merge the two groups using Union.
     *
     * OPTIMISATIONS:
     *
     * 1. Path Compression:
     *    Makes every visited node point directly
     *    to the root after Find.
     *
     * 2. Union by Size:
     *    Attach the smaller tree under the larger tree.
     *
     * ------------------------------------------------
     * TIME COMPLEXITY: O(E * α(V))
     * ------------------------------------------------
     *
     * V = number of nodes.
     * E = number of edges.
     *
     * α(V) is the inverse Ackermann function.
     * It grows so slowly that it is effectively
     * constant for practical input sizes.
     *
     * ------------------------------------------------
     * SPACE COMPLEXITY: O(V)
     * ------------------------------------------------
     *
     * Parent array: O(V).
     * Size array: O(V).
     */

    public int[] FindRedundantConnection(int[][] edges)
    {
        int n = edges.Length;

        // STEP 1:
        // Initially, every node is its own parent.
        //
        // Example:
        // parent[1] = 1
        // parent[2] = 2
        // parent[3] = 3
        //
        // Every node starts in a separate group.

        int[] parent = new int[n + 1];

        // Size tells us how many nodes belong
        // to each representative's group.
        int[] size = new int[n + 1];

        for (int i = 1; i <= n; i++)
        {
            parent[i] = i;
            size[i] = 1;
        }

        // STEP 2:
        // Process every edge.
        foreach (int[] edge in edges)
        {
            int a = edge[0];
            int b = edge[1];

            // Find the representative of both groups.
            int rootA = Find(a, parent);
            int rootB = Find(b, parent);

            // STEP 3:
            // If both nodes already have the same root,
            // they are already connected.
            //
            // Adding this edge creates a cycle.
            if (rootA == rootB)
            {
                return edge;
            }

            // STEP 4:
            // Otherwise, merge their groups.
            Union(rootA, rootB, parent, size);
        }

        // The problem guarantees that one redundant
        // connection exists, so this line is a fallback.
        return Array.Empty<int>();
    }

    /*
     * FIND:
     *
     * Returns the root representative of a node.
     *
     * Path compression makes future searches faster.
     */

    private int Find(int x, int[] parent)
    {
        // If x is not its own parent, it is not the root.
        if (parent[x] != x)
        {
            // Recursively find the root and directly
            // connect x to it.
            parent[x] = Find(parent[x], parent);
        }

        return parent[x];
    }

    /*
     * UNION:
     *
     * Merges two different groups.
     *
     * Union by Size:
     * Attach the smaller group under the larger group.
     */

    private void Union(
        int rootA,
        int rootB,
        int[] parent,
        int[] size)
    {
        // If group A is smaller, attach it under B.
        if (size[rootA] < size[rootB])
        {
            parent[rootA] = rootB;

            // The size of B increases.
            size[rootB] += size[rootA];
        }
        else
        {
            // Otherwise, attach B under A.
            parent[rootB] = rootA;

            // The size of A increases.
            size[rootA] += size[rootB];
        }
    }
}
