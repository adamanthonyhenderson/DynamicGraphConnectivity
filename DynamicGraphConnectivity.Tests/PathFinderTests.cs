using DynamicGraphConnectivity.Models;
using DynamicGraphConnectivity.Services;
using Xunit;

namespace DynamicGraphConnectivity.Tests;

public class PathFinderTests
{
    [Fact]
    public void FindShortestPath_DirectConnection_ReturnsShortestPath()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddEdge("a", "b");

        var pathFinder = new PathFinder();

        // Act
        var path = pathFinder.FindShortestPath(graph, "a", "b");

        // Assert
        Assert.NotNull(path);
        Assert.Equal(2, path.Count);
        Assert.Equal("a", path[0]);
        Assert.Equal("b", path[1]);
    }

    [Fact]
    public void FindShortestPath_MultipleHops_ReturnsShortestPath()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddEdge("a", "b");
        graph.AddEdge("b", "c");

        var pathFinder = new PathFinder();

        // Act
        var path = pathFinder.FindShortestPath(graph, "a", "c");

        // Assert
        Assert.NotNull(path);
        Assert.Equal(3, path.Count);
        Assert.Equal(new[] { "a", "b", "c" }, path);
    }

    [Fact]
    public void FindShortestPath_NoPath_ReturnsNull()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddEdge("a", "b");
        // c is disconnected

        var pathFinder = new PathFinder();

        // Act
        var path = pathFinder.FindShortestPath(graph, "a", "c");

        // Assert
        Assert.Null(path);
    }

    [Fact]
    public void FindShortestPath_SameNode_ReturnsSingleNode()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        var pathFinder = new PathFinder();

        // Act
        var path = pathFinder.FindShortestPath(graph, "a", "a");

        // Assert
        Assert.NotNull(path);
        Assert.Single(path);
        Assert.Equal("a", path[0]);
    }

    [Fact]
    public void FindShortestPath_ComplexGraph_ReturnsShortestPath()
    {
        // Arrange - Create a graph where multiple paths exist
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddNode("d");
        graph.AddNode("e");

        // Create two paths from a to e:
        // Path 1: a -> b -> e (length 2)
        // Path 2: a -> c -> d -> e (length 3)
        graph.AddEdge("a", "b");
        graph.AddEdge("b", "e");
        graph.AddEdge("a", "c");
        graph.AddEdge("c", "d");
        graph.AddEdge("d", "e");

        var pathFinder = new PathFinder();

        // Act
        var path = pathFinder.FindShortestPath(graph, "a", "e");

        // Assert
        Assert.NotNull(path);
        Assert.Equal(3, path.Count); // Should take shorter path
        Assert.Equal(new[] { "a", "b", "e" }, path);
    }

    [Fact]
    public void FindShortestPath_StartNodeDoesNotExist_ThrowsException()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("b");

        var pathFinder = new PathFinder();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            pathFinder.FindShortestPath(graph, "a", "b"));
    }

    [Fact]
    public void FindShortestPath_EndNodeDoesNotExist_ThrowsException()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        var pathFinder = new PathFinder();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            pathFinder.FindShortestPath(graph, "a", "b"));
    }

    [Fact]
    public void FindShortestPath_GraphWithCycle_FindsPath()
    {
        // Arrange - Create a graph with a cycle
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddNode("d");

        graph.AddEdge("a", "b");
        graph.AddEdge("b", "c");
        graph.AddEdge("c", "d");
        graph.AddEdge("d", "a"); // Creates a cycle

        var pathFinder = new PathFinder();

        // Act
        var path = pathFinder.FindShortestPath(graph, "a", "c");

        // Assert
        Assert.NotNull(path);
        Assert.Equal(3, path.Count);
        Assert.Equal(new[] { "a", "b", "c" }, path);
    }
}
