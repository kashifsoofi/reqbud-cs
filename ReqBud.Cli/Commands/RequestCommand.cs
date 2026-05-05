using System.CommandLine;
using ReqBud.Cli.Actions;

namespace ReqBud.Cli.Commands;

public class RequestCommand : RootCommand
{
    private readonly Argument<string> _urlArgument = new ("url");
    
    public RequestCommand(IEnumerable<Command> subCommands, GetAction action)
    {
        foreach (var subCommand in subCommands)
        {
            Add(subCommand);
        }

        Arguments.Add(_urlArgument);
        Action = action;
    }
}