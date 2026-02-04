using DynamicGraphConnectivity.Models;
using Xunit;

namespace DynamicGraphConnectivity.Tests;

public class GraphTests
{
    [Fact]
    public void AddNode_NewNode_ReturnsTrue()
    {
        // Arrange
        var graph = new Graph();

        // Act
        var result = graph.AddNode("a");

        // Assert
        Assert.True(result);
        Assert.True(graph.NodeExists("a"));
    }

    [Fact]
    public void AddNode_DuplicateNode_ReturnsFalse()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        // Act
        var result = graph.AddNode("a");

        // Assert
        Assert.False(result);
        Assert.Equal(1, graph.NodeCount);
    }

    [Fact]
    public void AddNode_EmptyName_ThrowsException()
    {
        // Arrange
        var graph = new Graph();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => graph.AddNode(""));
        Assert.Throws<ArgumentException>(() => graph.AddNode("   "));
    }

    [Fact]
    public void RemoveNode_ExistingNode_ReturnsTrue()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        // Act
        var result = graph.RemoveNode("a");

        // Assert
        Assert.True(result);
        Assert.False(graph.NodeExists("a"));
    }

    [Fact]
    public void RemoveNode_NonExistentNode_ReturnsFalse()
    {
        // Arrange
        var graph = new Graph();

        // Act
        var result = graph.RemoveNode("a");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void RemoveNode_WithEdges_RemovesAllConnectedEdges()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddEdge("a", "b");
        graph.AddEdge("a", "c");

        // Act
        graph.RemoveNode("a");

        // Assert
        Assert.False(graph.NodeExists("a"));
        // b and c should still exist but have no edges
        Assert.True(graph.NodeExists("b"));
        Assert.True(graph.NodeExists("c"));
        Assert.Empty(graph.GetNeighbors("b"));
        Assert.Empty(graph.GetNeighbors("c"));
    }

    [Fact]
    public void AddEdge_ValidNodes_ReturnsTrue()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");

        // Act
        var result = graph.AddEdge("a", "b");

        // Assert
        Assert.True(result);
        Assert.Contains("b", graph.GetNeighbors("a"));
        Assert.Contains("a", graph.GetNeighbors("b"));
    }

    [Fact]
    public void AddEdge_DuplicateEdge_ReturnsFalse()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddEdge("a", "b");

        // Act
        var result = graph.AddEdge("a", "b");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void AddEdge_NonExistentNode_ThrowsException()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => graph.AddEdge("a", "b"));
    }

    [Fact]
    public void AddEdge_BothNodesNonExistent_ThrowsException()
    {
        // Arrange
        var graph = new Graph();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => graph.AddEdge("a", "b"));
    }

    [Fact]
    public void RemoveEdge_ExistingEdge_ReturnsTrue()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddEdge("a", "b");

        // Act
        var result = graph.RemoveEdge("a", "b");

        // Assert
        Assert.True(result);
        Assert.DoesNotContain("b", graph.GetNeighbors("a"));
        Assert.DoesNotContain("a", graph.GetNeighbors("b"));
    }

    [Fact]
    public void RemoveEdge_NonExistentEdge_ReturnsFalse()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");

        // Act
        var result = graph.RemoveEdge("a", "b");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void RemoveEdge_NonExistentNode_ReturnsFalse()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        // Act
        var result = graph.RemoveEdge("a", "b");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetNeighbors_NodeWithEdges_ReturnsAllNeighbors()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");
        graph.AddNode("b");
        graph.AddNode("c");
        graph.AddEdge("a", "b");
        graph.AddEdge("a", "c");

        // Act
        var neighbors = graph.GetNeighbors("a").ToList();

        // Assert
        Assert.Equal(2, neighbors.Count);
        Assert.Contains("b", neighbors);
        Assert.Contains("c", neighbors);
    }

    [Fact]
    public void GetNeighbors_NodeWithoutEdges_ReturnsEmpty()
    {
        // Arrange
        var graph = new Graph();
        graph.AddNode("a");

        // Act
        var neighbors = graph.GetNeighbors("a");

        // Assert
        Assert.Empty(neighbors);
    }

    [Fact]
    public void GetNeighbors_NonExistentNode_ThrowsException()
    {
        // Arrange
        var graph = new Graph();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => graph.GetNeighbors("a"));
    }
}
