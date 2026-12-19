
using System;
using System.Collections.Generic;

// public class Node
// {
//     public int val;
//     public IList<Node> neighbors;

//     public Node()
//     {
//         val = 0;
//         neighbors = new List<Node>();
//     }

//     public Node(int val)
//     {
//         this.val = val;
//         neighbors = new List<Node>();
//     }

//     public Node(int val, IList<Node> neighbors)
//     {
//         this.val = val;
//         this.neighbors = neighbors;
//     }
// }

public class Solution
{
    /*
     * PROBLEM: Clone Graph (LeetCode 133)
     *
     * Given a reference to a node in a connected,
     * undirected graph, return a deep copy of that graph.
     *
     * Every cloned node must:
     * 1. Be a new object.
     * 2. Have the same value as the original.
     * 3. Have connections to cloned neighbours.
     * 4. Never reference an original node.
     *
     * -------------------------------------------------
     * APPROACH: DFS + DICTIONARY (HASH MAP)
     * -------------------------------------------------
     *
     * We use a Dictionary to remember the relationship
     * between original nodes and their cloned counterparts.
     *
     * Original Node -> Cloned Node
     *
     * Example:
     *
     * Original 1 -> Clone 1
     * Original 2 -> Clone 2
     * Original 3 -> Clone 3
     *
     * WHY DO WE NEED THIS DICTIONARY?
     *
     * Graphs can contain cycles.
     *
     * Example:
     *
     * 1 -> 2 -> 3 -> 1
     *
     * Without tracking visited nodes, DFS would repeatedly
     * revisit the same nodes and recurse indefinitely.
     *
     * The dictionary prevents this.
     *
     * -------------------------------------------------
     * ALGORITHM
     * -------------------------------------------------
     *
     * 1. If the input node is null, return null.
     *
     * 2. Create an empty dictionary.
     *
     * 3. Start DFS from the given original node.
     *
     * 4. Inside DFS:
     *
     *    a. If the original node already exists in the
     *       dictionary, return its existing clone.
     *
     *    b. Otherwise, create a new node with the same value.
     *
     *    c. Immediately store the original-to-clone mapping.
     *
     *    d. Recursively clone each original neighbour.
     *
     *    e. Add each cloned neighbour to the cloned node.
     *
     * 5. Return the cloned starting node.
     *
     * CRITICAL:
     *
     * Store the clone in the dictionary BEFORE exploring
     * neighbours. Otherwise, cycles can cause infinite recursion.
     *
     * -------------------------------------------------
     * TIME COMPLEXITY: O(V + E)
     * -------------------------------------------------
     *
     * V = number of vertices (nodes).
     * E = number of edges.
     *
     * Every node is cloned once.
     * Every adjacency entry is examined once.
     *
     * Therefore: O(V + E).
     *
     * -------------------------------------------------
     * SPACE COMPLEXITY: O(V)
     * -------------------------------------------------
     *
     * Dictionary stores one mapping per original node: O(V).
     *
     * DFS recursion stack can reach O(V) in the worst case.
     *
     * Total auxiliary space: O(V).
     *
     * The cloned graph itself requires O(V + E) space.
     */

    public Node CloneGraph(Node node)
    {
        // EDGE CASE:
        // If the input graph has no starting node,
        // there is nothing to clone.
        if (node == null)
        {
            return null;
        }

        // Maps each original node object to its cloned node.
        //
        // We use the original NODE as the dictionary key,
        // not node.val.
        //
        // Why?
        // Two different graph nodes could theoretically
        // have the same value.
        Dictionary<Node, Node> visited = new();

        // Begin cloning from the given starting node.
        return DFS(node, visited);
    }

    private Node DFS(Node original, Dictionary<Node, Node> visited)
    {
        // STEP 1:
        // Check whether this original node has already
        // been cloned.
        //
        // If it exists, return the existing clone.
        //
        // This prevents:
        // - Duplicate cloned objects.
        // - Infinite recursion caused by cycles.
        if (visited.ContainsKey(original))
        {
            return visited[original];
        }

        // STEP 2:
        // Create a new node with the same value.
        //
        // This is a completely new object.
        // It is not the original node.
        Node clone = new Node(original.val);

        // STEP 3: VERY IMPORTANT!
        //
        // Save the mapping BEFORE exploring neighbours.
        //
        // Imagine:
        //
        // Original 1 -> Original 2 -> Original 1
        //
        // When DFS reaches Original 1 again,
        // it will find its clone in this dictionary.
        //
        // This is how we safely handle graph cycles.
        visited[original] = clone;

        // STEP 4:
        // Explore every neighbour of the original node.
        foreach (Node neighbour in original.neighbors)
        {
            // Recursively clone the neighbour.
            //
            // DFS either:
            // 1. Creates a new clone, or
            // 2. Returns an already existing clone.
            Node clonedNeighbour = DFS(neighbour, visited);

            // STEP 5:
            // Connect the cloned node to the cloned neighbour.
            //
            // Never add the original neighbour here.
            clone.neighbors.Add(clonedNeighbour);
        }

        // STEP 6:
        // Return the fully connected cloned node.
        return clone;
    }
}
