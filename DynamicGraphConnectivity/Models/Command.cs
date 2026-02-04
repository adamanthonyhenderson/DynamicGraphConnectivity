namespace DynamicGraphConnectivity.Models;

/// <summary>
/// Represents a parsed command from user input.
/// </summary>
public class Command
{
    public CommandType Type { get; set; }
    public string[] Parameters { get; set; }

    public Command(CommandType type, params string[] parameters)
    {
        Type = type;
        Parameters = parameters;
    }
}

/// <summary>
/// Enumeration of supported command types.
/// </summary>
public enum CommandType
{
    AddNode,
    DeleteNode,
    AddEdge,
    DeleteEdge,
    Query,
    Invalid
}
