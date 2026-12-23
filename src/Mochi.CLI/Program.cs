using System.Globalization;
using Mochi.CLI;

// System.CommandLine localizes its help labels using the OS culture. Force
// en-US so the CLI is consistently English (no partial Spanish help).
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
Thread.CurrentThread.CurrentCulture = culture;
Thread.CurrentThread.CurrentUICulture = culture;

var rootCommand = CliCommands.Create();
return await rootCommand.Parse(args).InvokeAsync();
