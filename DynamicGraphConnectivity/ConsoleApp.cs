using DynamicGraphConnectivity.Models;
using DynamicGraphConnectivity.Services;

namespace DynamicGraphConnectivity;

/// <summary>
/// Main console application that handles the command loop and user interaction.
/// </summary>
public class ConsoleApp
{
    private readonly Graph _graph;
    private readonly PathFinder _pathFinder;
    private readonly CommandParser _parser;

    public ConsoleApp()
    {
        _graph = new Graph();
        _pathFinder = new PathFinder();
        _parser = new CommandParser();
    }

    /// <summary>
    /// Runs the main application loop, processing commands until exit.
    /// </summary>
    public void Run()
    {
        Console.WriteLine("Dynamic Graph Connectivity");
        Console.WriteLine("Type 'exit' to quit\n");

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            if (input.Trim().ToLower() == "exit")
                break;

            ProcessCommand(input);
        }
    }

    /// <summary>
    /// Processes a single command and displays the appropriate output.
    /// </summary>
    private void ProcessCommand(string input)
    {
        var command = _parser.Parse(input);

        try
        {
            switch (command.Type)
            {
                case CommandType.AddNode:
                    HandleAddNode(command.Parameters[0]);
                    break;

                case CommandType.DeleteNode:
                    HandleDeleteNode(command.Parameters[0]);
                    break;

                case CommandType.AddEdge:
                    HandleAddEdge(command.Parameters[0], command.Parameters[1]);
                    break;

                case CommandType.DeleteEdge:
                    HandleDeleteEdge(command.Parameters[0], command.Parameters[1]);
                    break;

                case CommandType.Query:
                    HandleQuery(command.Parameters[0], command.Parameters[1]);
                    break;

                case CommandType.Invalid:
                    Console.WriteLine(_parser.GetHelpMessage());
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void HandleAddNode(string nodeName)
    {
        _graph.AddNode(nodeName);
        Console.WriteLine("done.");
    }

    private void HandleDeleteNode(string nodeName)
    {
        if (_graph.RemoveNode(nodeName))
            Console.WriteLine("done.");
        else
            Console.WriteLine($"Error: Node '{nodeName}' does not exist.");
    }

    private void HandleAddEdge(string node1, string node2)
    {
        _graph.AddEdge(node1, node2);
        Console.WriteLine("done.");
    }

    private void HandleDeleteEdge(string node1, string node2)
    {
        if (_graph.RemoveEdge(node1, node2))
            Console.WriteLine("done.");
        else
            Console.WriteLine($"Error: Edge between '{node1}' and '{node2}' does not exist.");
    }

    private void HandleQuery(string start, string end)
    {
        var path = _pathFinder.FindShortestPath(_graph, start, end);

        if (path == null)
        {
            Console.WriteLine($"No path exists between '{start}' and '{end}'.");
        }
        else
        {
            Console.WriteLine(string.Join(" --> ", path));
        }
    }
}
