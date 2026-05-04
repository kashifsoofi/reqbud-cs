using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using ReqBud.Cli.Actions;
using ReqBud.Cli.Commands;

var services = new ServiceCollection()
    .AddSingleton<GetAction>()
    .AddSingleton<Command, GetCommand>()
    .AddSingleton<RequestCommand>();

var serviceProvider = services.BuildServiceProvider();

var rootCommand = serviceProvider.GetRequiredService<RequestCommand>();
var parseResult = rootCommand.Parse(args);
await parseResult.InvokeAsync();