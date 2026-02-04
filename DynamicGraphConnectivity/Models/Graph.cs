namespace DynamicGraphConnectivity.Models;

/// <summary>
/// Represents an undirected graph using an adjacency list implementation.
/// Provides operations to add/remove nodes and edges.
/// </summary>
public class Graph
{
    // Using Dictionary for O(1) node lookup and HashSet for O(1) edge operations
    private readonly Dictionary<string, HashSet<string>> _adjacencyList;

    public Graph()
    {
        _adjacencyList = new Dictionary<string, HashSet<string>>();
    }

    /// <summary>
    /// Adds a new node to the graph.
    /// </summary>
    /// <param name="nodeName">The name of the node to add</param>
    /// <returns>True if node was added, false if it already exists</returns>
    public bool AddNode(string nodeName)
    {
        if (string.IsNullOrWhiteSpace(nodeName))
            throw new ArgumentException("Node name cannot be empty or whitespace.");

        if (_adjacencyList.ContainsKey(nodeName))
            return false;

        _adjacencyList[nodeName] = new HashSet<string>();
        return true;
    }

    /// <summary>
    /// Removes a node and all its connected edges from the graph.
    /// </summary>
    /// <param name="nodeName">The name of the node to remove</param>
    /// <returns>True if node was removed, false if it doesn't exist</returns>
    public bool RemoveNode(string nodeName)
    {
        if (!_adjacencyList.ContainsKey(nodeName))
            return false;

        // Remove all edges pointing to this node from other nodes
        foreach (var neighbor in _adjacencyList[nodeName])
        {
            _adjacencyList[neighbor].Remove(nodeName);
        }

        // Remove the node itself
        _adjacencyList.Remove(nodeName);
        return true;
    }

    /// <summary>
    /// Adds an undirected edge between two nodes.
    /// </summary>
    /// <param name="node1">First node</param>
    /// <param name="node2">Second node</param>
    /// <returns>True if edge was added, false if it already exists</returns>
    public bool AddEdge(string node1, string node2)
    {
        if (!_adjacencyList.ContainsKey(node1))
            throw new InvalidOperationException($"Node '{node1}' does not exist.");

        if (!_adjacencyList.ContainsKey(node2))
            throw new InvalidOperationException($"Node '{node2}' does not exist.");

        // Check if edge already exists
        if (_adjacencyList[node1].Contains(node2))
            return false;

        // Add edge in both directions (undirected graph)
        _adjacencyList[node1].Add(node2);
        _adjacencyList[node2].Add(node1);
        return true;
    }

    /// <summary>
    /// Removes an undirected edge between two nodes.
    /// </summary>
    /// <param name="node1">First node</param>
    /// <param name="node2">Second node</param>
    /// <returns>True if edge was removed, false if it doesn't exist</returns>
    public bool RemoveEdge(string node1, string node2)
    {
        if (!_adjacencyList.ContainsKey(node1) || !_adjacencyList.ContainsKey(node2))
            return false;

        if (!_adjacencyList[node1].Contains(node2))
            return false;

        // Remove edge from both directions
        _adjacencyList[node1].Remove(node2);
        _adjacencyList[node2].Remove(node1);
        return true;
    }

    /// <summary>
    /// Checks if a node exists in the graph.
    /// </summary>
    public bool NodeExists(string nodeName)
    {
        return _adjacencyList.ContainsKey(nodeName);
    }

    /// <summary>
    /// Gets all neighbors of a given node.
    /// </summary>
    public IEnumerable<string> GetNeighbors(string nodeName)
    {
        if (!_adjacencyList.ContainsKey(nodeName))
            throw new InvalidOperationException($"Node '{nodeName}' does not exist.");

        return _adjacencyList[nodeName];
    }

    /// <summary>
    /// Gets all nodes in the graph.
    /// </summary>
    public IEnumerable<string> GetAllNodes()
    {
        return _adjacencyList.Keys;
    }

    /// <summary>
    /// Gets the total number of nodes in the graph.
    /// </summary>
    public int NodeCount => _adjacencyList.Count;
}
