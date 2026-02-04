using DynamicGraphConnectivity.Models;
using DynamicGraphConnectivity.Services;
using Xunit;

namespace DynamicGraphConnectivity.Tests;

public class IntegrationTests
{
    [Fact]
    public void ExampleScenarioFromRequirements_WorksCorrectly()
    {
        // This test recreates the exact scenario from the requirements document
        var graph = new Graph();
        var pathFinder = new PathFinder();

        // add node a
        Assert.True(graph.AddNode("a"));

        // add node b
        Assert.True(graph.AddNode("b"));

        // add node c
        Assert.True(graph.AddNode("c"));

        // add node d
        Assert.True(graph.AddNode("d"));

        // add edge a b
        Assert.True(graph.AddEdge("a", "b"));

        // add edge b c
        Assert.True(graph.AddEdge("b", "c"));

        // add edge a d
        Assert.True(graph.AddEdge("a", "d"));

        // query a c - should return: a --> b --> c
        var path = pathFinder.FindShortestPath(graph, "a", "c");
        Assert.NotNull(path);
        Assert.Equal(new[] { "a", "b", "c" }, path);
    }

    [Fact]
    public void CommandParser_ParsesAllCommandTypesCorrectly()
    {
        var parser = new CommandParser();

        // Test add node
        var cmd1 = parser.Parse("add node x");
        Assert.Equal(CommandType.AddNode, cmd1.Type);
        Assert.Equal("x", cmd1.Parameters[0]);

        // Test delete node
        var cmd2 = parser.Parse("delete node y");
        Assert.Equal(CommandType.DeleteNode, cmd2.Type);
        Assert.Equal("y", cmd2.Parameters[0]);

        // Test add edge
        var cmd3 = parser.Parse("add edge a b");
        Assert.Equal(CommandType.AddEdge, cmd3.Type);
        Assert.Equal("a", cmd3.Parameters[0]);
        Assert.Equal("b", cmd3.Parameters[1]);

        // Test delete edge
        var cmd4 = parser.Parse("delete edge x y");
        Assert.Equal(CommandType.DeleteEdge, cmd4.Type);
        Assert.Equal("x", cmd4.Parameters[0]);
        Assert.Equal("y", cmd4.Parameters[1]);

        // Test query
        var cmd5 = parser.Parse("query start end");
        Assert.Equal(CommandType.Query, cmd5.Type);
        Assert.Equal("start", cmd5.Parameters[0]);
        Assert.Equal("end", cmd5.Parameters[1]);
    }

    [Fact]
    public void CommandParser_InvalidCommands_ReturnsInvalid()
    {
        var parser = new CommandParser();

        Assert.Equal(CommandType.Invalid, parser.Parse("").Type);
        Assert.Equal(CommandType.Invalid, parser.Parse("add").Type);
        Assert.Equal(CommandType.Invalid, parser.Parse("random command").Type);
        Assert.Equal(CommandType.Invalid, parser.Parse("add node").Type); // Missing parameter
        Assert.Equal(CommandType.Invalid, parser.Parse("add edge a").Type); // Missing parameter
    }

    [Fact]
    public void ComplexGraphOperations_DeleteNodeWithEdges_WorksCorrectly()
    {
        var graph = new Graph();
        var pathFinder = new PathFinder();

        // Build graph: a-b-c-d
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddNode("d");
        graph.AddEdge("a", "b");
        graph.AddEdge("b", "c");
        graph.AddEdge("c", "d");

        // Initially, path exists from a to d
        var pathBefore = pathFinder.FindShortestPath(graph, "a", "d");
        Assert.NotNull(pathBefore);

        // Delete node b (which is in the middle)
        Assert.True(graph.RemoveNode("b"));

        // Now path should not exist from a to d
        var pathAfter = pathFinder.FindShortestPath(graph, "a", "d");
        Assert.Null(pathAfter);

        // But c and d should still be connected
        var pathCD = pathFinder.FindShortestPath(graph, "c", "d");
        Assert.NotNull(pathCD);
        Assert.Equal(new[] { "c", "d" }, pathCD);
    }

    [Fact]
    public void ComplexGraphOperations_AddAndRemoveEdges_MaintainsCorrectPaths()
    {
        var graph = new Graph();
        var pathFinder = new PathFinder();

        // Create nodes
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");

        // Initially no path from a to c
        var path1 = pathFinder.FindShortestPath(graph, "a", "c");
        Assert.Null(path1);

        // Add edges to create path: a-b-c
        graph.AddEdge("a", "b");
        graph.AddEdge("b", "c");

        var path2 = pathFinder.FindShortestPath(graph, "a", "c");
        Assert.NotNull(path2);
        Assert.Equal(new[] { "a", "b", "c" }, path2);

        // Add direct edge a-c (shorter path)
        graph.AddEdge("a", "c");

        var path3 = pathFinder.FindShortestPath(graph, "a", "c");
        Assert.NotNull(path3);
        Assert.Equal(new[] { "a", "c" }, path3);

        // Remove direct edge
        graph.RemoveEdge("a", "c");

        var path4 = pathFinder.FindShortestPath(graph, "a", "c");
        Assert.NotNull(path4);
        Assert.Equal(new[] { "a", "b", "c" }, path4);
    }

    [Fact]
    public void LargeGraph_PerformanceTest()
    {
        var graph = new Graph();
        var pathFinder = new PathFinder();

        // Create a chain of 100 nodes
        for (int i = 0; i < 100; i++)
        {
            graph.AddNode($"node{i}");
        }

        for (int i = 0; i < 99; i++)
        {
            graph.AddEdge($"node{i}", $"node{i + 1}");
        }

        // Find path from start to end
        var path = pathFinder.FindShortestPath(graph, "node0", "node99");

        Assert.NotNull(path);
        Assert.Equal(100, path.Count);
        Assert.Equal("node0", path[0]);
        Assert.Equal("node99", path[99]);
    }
}
