using DynamicGraphConnectivity.Models;

namespace DynamicGraphConnectivity.Services;

/// <summary>
/// Provides pathfinding functionality using Breadth-First Search (BFS).
/// BFS guarantees the shortest path in an unweighted graph.
/// </summary>
public class PathFinder
{
    /// <summary>
    /// Finds the shortest path between two nodes using BFS.
    /// </summary>
    /// <param name="graph">The graph to search</param>
    /// <param name="start">Starting node</param>
    /// <param name="end">Target node</param>
    /// <returns>List of node names representing the path, or null if no path exists</returns>
    public List<string>? FindShortestPath(Graph graph, string start, string end)
    {
        if (!graph.NodeExists(start))
            throw new InvalidOperationException($"Start node '{start}' does not exist.");

        if (!graph.NodeExists(end))
            throw new InvalidOperationException($"End node '{end}' does not exist.");

        // Special case: start and end are the same
        if (start == end)
            return new List<string> { start };

        // BFS setup
        var queue = new Queue<string>();
        var visited = new HashSet<string>();
        var parent = new Dictionary<string, string>();

        queue.Enqueue(start);
        visited.Add(start);

        // BFS traversal
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            // Explore neighbors
            foreach (var neighbor in graph.GetNeighbors(current))
            {
                if (visited.Contains(neighbor))
                    continue;

                visited.Add(neighbor);
                parent[neighbor] = current;
                queue.Enqueue(neighbor);

                // Found the target
                if (neighbor == end)
                {
                    return ReconstructPath(parent, start, end);
                }
            }
        }

        // No path found
        return null;
    }

    /// <summary>
    /// Reconstructs the path from start to end using the parent tracking dictionary.
    /// </summary>
    private List<string> ReconstructPath(Dictionary<string, string> parent, string start, string end)
    {
        var path = new List<string>();
        var current = end;

        // Trace back from end to start
        while (current != start)
        {
            path.Add(current);
            current = parent[current];
        }

        path.Add(start);
        path.Reverse(); // Reverse to get start -> end order

        return path;
    }
}
