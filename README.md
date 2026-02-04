# Dynamic Graph Connectivity

A console application that maintains an in-memory graph structure and supports dynamic operations including adding/removing nodes and edges, and finding shortest paths between nodes.

## Overview

This application implements an **undirected graph** using an **adjacency list** data structure. It supports real-time graph manipulation and pathfinding queries through a simple command-line interface.

## Features

- **Add/Remove Nodes**: Dynamically add or remove vertices from the graph
- **Add/Remove Edges**: Create or destroy connections between nodes
- **Shortest Path Queries**: Find the shortest path between any two nodes using BFS
- **Error Handling**: Graceful handling of invalid operations with helpful error messages
- **Comprehensive Testing**: Full unit and integration test coverage

## Architecture

### Project Structure

```
DynamicGraphConnectivity/
├── Models/
│   ├── Graph.cs              - Core graph data structure (adjacency list)
│   └── Command.cs            - Command representation and types
├── Services/
│   ├── PathFinder.cs         - BFS-based shortest path algorithm
│   └── CommandParser.cs      - Command parsing and validation
├── ConsoleApp.cs             - Main application loop
└── Program.cs                - Entry point

DynamicGraphConnectivity.Tests/
├── GraphTests.cs             - Unit tests for Graph class
├── PathFinderTests.cs        - Unit tests for PathFinder
└── IntegrationTests.cs       - End-to-end scenario tests
```

### Key Design Decisions

1. **Adjacency List Implementation**
   - Uses `Dictionary<string, HashSet<string>>` for O(1) lookups
   - Memory efficient for sparse graphs
   - Easy to iterate through neighbors

2. **BFS for Pathfinding**
   - Guarantees shortest path in unweighted graphs
   - Time complexity: O(V + E)
   - Simple and reliable

3. **Undirected Graph**
   - Edges are bidirectional
   - Adding edge A-B also creates B-A

## Building and Running

### Prerequisites

- .NET 8.0 SDK or later

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project DynamicGraphConnectivity
```

### Run Tests

```bash
dotnet test
```

## Usage

### Supported Commands

```
add node <name>                  - Add a new node to the graph
delete node <name>               - Remove a node and all its edges
add edge <node1> <node2>         - Create an edge between two nodes
delete edge <node1> <node2>      - Remove an edge between two nodes
query <node1> <node2>            - Find shortest path between nodes
exit                             - Exit the application
```

### Example Session

```
Dynamic Graph Connectivity
Type 'exit' to quit

> add node a
done.
> add node b
done.
> add node c
done.
> add node d
done.
> add edge a b
done.
> add edge b c
done.
> add edge a d
done.
> query a c
a --> b --> c
> query a d
a --> d
> delete edge a b
done.
> query a c
a --> d
(no direct path through b anymore, would need more edges)
> exit
```

## Implementation Details

### Graph Class

The `Graph` class maintains the adjacency list and provides:
- Node management (add/remove)
- Edge management (add/remove)
- Neighbor lookup
- Node existence checking

**Time Complexities:**
- Add Node: O(1)
- Remove Node: O(E) where E is the number of edges connected to the node
- Add Edge: O(1) average
- Remove Edge: O(1) average
- Get Neighbors: O(1) lookup, O(k) iteration where k is degree of node

### PathFinder Class

Implements **Breadth-First Search (BFS)** algorithm:
- Explores graph level by level
- Tracks visited nodes to avoid cycles
- Uses parent tracking for path reconstruction
- Guaranteed to find shortest path in unweighted graphs

**Algorithm Steps:**
1. Start from source node
2. Visit all direct neighbors
3. Then visit neighbors of neighbors
4. Continue until target is found
5. Reconstruct path using parent tracking

### CommandParser Class

Parses user input into structured `Command` objects:
- Splits input by whitespace
- Validates command format
- Returns appropriate command type
- Provides helpful error messages for invalid input

## Testing

The test suite includes:

### Unit Tests
- **GraphTests**: 14 tests covering all Graph operations
- **PathFinderTests**: 8 tests covering various pathfinding scenarios

### Integration Tests
- Full command-line scenario from requirements
- Command parser validation
- Complex graph operations
- Performance test with 100-node chain

### Test Coverage
- Add/remove nodes (including edge cases)
- Add/remove edges (including duplicates)
- Shortest path finding (simple, complex, no path)
- Graph with cycles
- Disconnected components
- Error handling

Run with coverage report:
```bash
dotnet test /p:CollectCoverage=true
```

## Error Handling

The application handles:
- Invalid command syntax
- Non-existent nodes
- Duplicate operations
- Empty or whitespace input
- Paths that don't exist

All errors provide clear, actionable feedback to the user.

## Potential Extensions

The architecture supports easy extension for:
1. **Weighted Edges** - Replace BFS with Dijkstra's algorithm
2. **Directed Graphs** - Modify edge operations to be unidirectional
3. **Persistence** - Save/load graph state from file
4. **Graph Visualization** - Display current graph structure
5. **Advanced Queries** - All paths, K shortest paths, cycle detection
6. **Graph Metrics** - Connected components, centrality measures

## Performance Considerations

- **Memory**: O(V + E) where V is vertices and E is edges
- **Scalability**: Tested with graphs up to 100 nodes
- **Efficiency**: All operations are optimal for chosen data structure
- **No Memory Leaks**: HashSet prevents duplicate edges automatically

## Notes for Interview

### Why These Choices?

1. **Adjacency List over Adjacency Matrix**
   - Space efficient: O(V + E) vs O(V²)
   - Better for sparse graphs (most real-world graphs)
   - Faster neighbor iteration

2. **BFS over DFS**
   - Guarantees shortest path
   - More intuitive for pathfinding
   - DFS would find *a* path but not necessarily shortest

3. **HashSet for Neighbors**
   - O(1) edge existence check
   - Prevents duplicate edges automatically
   - Fast add/remove operations

### Common Interview Questions

**Q: How would you handle weighted edges?**
A: Replace BFS with Dijkstra's algorithm using a priority queue. Track cumulative weights instead of hop count.

**Q: How would you make this a directed graph?**
A: Only add edge in one direction in AddEdge method. Remove the reciprocal edge addition.

**Q: What if we need all paths, not just shortest?**
A: Use DFS with backtracking to explore all possible paths. Track current path and accumulate all successful paths.

**Q: How would you detect cycles?**
A: During BFS/DFS, if we encounter a visited node that isn't the parent, we've found a cycle.

**Q: How does this scale to millions of nodes?**
A: Current implementation is memory efficient. For very large graphs, consider: database storage, graph databases (Neo4j), or distributed graph processing (GraphX).
