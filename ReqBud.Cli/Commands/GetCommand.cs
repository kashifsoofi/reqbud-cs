using System.CommandLine;
using ReqBud.Cli.Actions;

namespace ReqBud.Cli.Commands;

public class GetCommand : Command
{
    private readonly Argument<string> _urlArgument = new ("url");
    
    public GetCommand(GetAction action) : base("get", "")
    {
        Arguments.Add(_urlArgument);
        
        Action = action;
    }
}