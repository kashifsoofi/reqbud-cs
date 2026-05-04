using System.CommandLine;
using System.CommandLine.Invocation;

namespace ReqBud.Cli.Actions;

public class GetAction : AsynchronousCommandLineAction
{
    public override async Task<int> InvokeAsync(ParseResult parseResult, CancellationToken cancellationToken = new CancellationToken())
    {
        var url = parseResult.GetRequiredValue<string>("url");

        var client = new HttpClient();
        var response = await client.GetAsync(url, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine(await response.Content.ReadAsStringAsync(cancellationToken));
        }
        
        return 0;
    }
}