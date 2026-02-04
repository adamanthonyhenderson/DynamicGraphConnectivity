# Dynamic Graph Connectivity - Design Document

## Problem Understanding

We need to build a console application that maintains an in-memory graph and supports:
1. Adding/removing nodes
2. Adding/removing edges (undirected graph based on requirements)
3. Finding shortest path between two nodes

## Architecture Overview

### Core Components

1. **Graph Class** - The main data structure
   - Stores nodes and their connections
   - Uses adjacency list representation for efficiency
   - Handles add/remove operations

2. **PathFinder Class** - Responsible for shortest path algorithm
   - Implements BFS (Breadth-First Search)
   - BFS is perfect for unweighted graphs to find shortest path
   - Returns the path as a list of node names

3. **CommandParser Class** - Parses and validates user input
   - Extracts command type and parameters
   - Validates command format
   - Returns structured command objects

4. **ConsoleApp Class** - Main application loop
   - Reads user input
   - Delegates to appropriate handlers
   - Displays results

## Design Decisions

### Why Adjacency List?
- Memory efficient for sparse graphs
- O(1) for checking if edge exists between neighbors
- Easy to iterate through neighbors for BFS
- Dynamic - easy to add/remove nodes and edges

### Why BFS for Pathfinding?
- Guarantees shortest path in unweighted graphs
- Time complexity: O(V + E) where V = vertices, E = edges
- Simple and reliable algorithm
- Level-by-level exploration ensures shortest path found first

### Data Structure Choice
```
Dictionary<string, HashSet<string>>
- Key: node name
- Value: set of connected neighbor names
```

Benefits:
- O(1) average case for node lookup
- HashSet ensures no duplicate edges
- Easy to check if edge exists
- Natural representation of graph

## Implementation Strategy

### Phase 1: Core Graph Implementation
- Build Graph class with Add/Remove node methods
- Implement Add/Remove edge methods
- Handle edge cases (removing non-existent nodes, etc.)

### Phase 2: Pathfinding
- Implement BFS algorithm
- Track visited nodes to avoid cycles
- Build path reconstruction logic

### Phase 3: Command Processing
- Parse commands using string splitting
- Validate input format
- Create command execution handlers

### Phase 4: Main Application Loop
- Read from Console
- Process commands
- Display appropriate output
- Handle errors gracefully

## Error Handling Strategy

1. **Invalid Commands** - Show helpful error message
2. **Non-existent Nodes** - Inform user when operations reference missing nodes
3. **Duplicate Operations** - Handle gracefully (e.g., adding existing node)
4. **No Path Found** - Clear message when nodes aren't connected

## Testing Strategy

### Unit Tests for Graph Class
- Add node (new and duplicate)
- Remove node (existing and non-existent)
- Add edge (new and duplicate)
- Remove edge (existing and non-existent)
- Edge cases: removing node with edges, self-loops

### Unit Tests for PathFinder
- Simple path (A -> B)
- Multi-hop path (A -> B -> C)
- No path exists
- Same start and end node
- Disconnected components

### Integration Tests
- Complete command sequences matching example
- Complex graph scenarios
- Error scenarios

## Example Walkthrough

```
Input: add node a
Graph State: {a: []}

Input: add node b
Graph State: {a: [], b: []}

Input: add edge a b
Graph State: {a: [b], b: [a]}  // Undirected edge

Input: query a b
BFS Process:
- Start at 'a', queue = [a]
- Visit 'a', explore neighbors: [b]
- Add 'b' to queue, queue = [b]
- Visit 'b' - this is our target!
- Reconstruct path: a -> b
Output: a --> b
```

## Potential Interview Extensions

Be prepared to modify for:
1. **Weighted edges** - Would need Dijkstra's algorithm instead of BFS
2. **Directed graph** - Modify edge addition to be one-way
3. **Persisting graph** - Save/load to file
4. **Multiple paths** - Find all paths or K shortest paths
5. **Graph visualization** - Display current graph state
6. **Cycle detection** - Check if graph has cycles
7. **Connected components** - Count/identify separate graph components

## Time Complexity Analysis

- **Add Node**: O(1)
- **Remove Node**: O(E) - must remove all connected edges
- **Add Edge**: O(1) average case
- **Remove Edge**: O(1) average case
- **Query (BFS)**: O(V + E)

Where V = number of vertices, E = number of edges

## Code Organization

```
DynamicGraphConnectivity/
├── DynamicGraphConnectivity.csproj
├── Program.cs                    // Entry point
├── Models/
│   ├── Graph.cs                  // Core graph data structure
│   └── Command.cs                // Command representation
├── Services/
│   ├── PathFinder.cs             // BFS implementation
│   └── CommandParser.cs          // Input parsing
└── ConsoleApp.cs                 // Main application logic

DynamicGraphConnectivity.Tests/
├── DynamicGraphConnectivity.Tests.csproj
├── GraphTests.cs                 // Graph unit tests
├── PathFinderTests.cs            // PathFinder unit tests
└── IntegrationTests.cs           // End-to-end tests
```

## Why This Approach?

1. **Separation of Concerns** - Each class has a single responsibility
2. **Testability** - Components can be tested independently
3. **Maintainability** - Easy to modify individual pieces
4. **Readability** - Clear naming and structure
5. **Scalability** - Can extend with new features easily

## Notes for Interview

- Be ready to explain BFS vs DFS vs Dijkstra
- Understand why HashSet for neighbors (no duplicates, O(1) lookup)
- Know the tradeoffs of adjacency list vs adjacency matrix
- Can discuss how to optimize for specific use cases
- Understand the difference between directed and undirected graphs
