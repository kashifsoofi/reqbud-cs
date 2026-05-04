using System.CommandLine;

namespace ReqBud.Cli.Commands;

public class RequestCommand : RootCommand
{
    public RequestCommand(IEnumerable<Command> subCommands)
    {
        foreach (var subCommand in subCommands)
        {
            Add(subCommand);
        }
    }
}