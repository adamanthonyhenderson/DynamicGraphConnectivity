using DynamicGraphConnectivity.Models;

namespace DynamicGraphConnectivity.Services;

/// <summary>
/// Parses user input into structured Command objects.
/// </summary>
public class CommandParser
{
    /// <summary>
    /// Parses a command string into a Command object.
    /// </summary>
    /// <param name="input">Raw user input</param>
    /// <returns>Parsed Command object</returns>
    public Command Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new Command(CommandType.Invalid);

        var parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2)
            return new Command(CommandType.Invalid);

        var action = parts[0].ToLower();
        var target = parts[1].ToLower();

        return (action, target, parts.Length) switch
        {
            ("add", "node", 3) => new Command(CommandType.AddNode, parts[2]),
            ("delete", "node", 3) => new Command(CommandType.DeleteNode, parts[2]),
            ("add", "edge", 4) => new Command(CommandType.AddEdge, parts[2], parts[3]),
            ("delete", "edge", 4) => new Command(CommandType.DeleteEdge, parts[2], parts[3]),
            ("query", _, 3) => new Command(CommandType.Query, parts[1], parts[2]),
            _ => new Command(CommandType.Invalid)
        };
    }

    /// <summary>
    /// Gets a user-friendly error message for invalid commands.
    /// </summary>
    public string GetHelpMessage()
    {
        return @"Invalid command. Supported commands:
  add node <name>
  delete node <name>
  add edge <node1> <node2>
  delete edge <node1> <node2>
  query <node1> <node2>";
    }
}
