using Microsoft.Extensions.Configuration;
using MoreAppBuilder;

// set once in the Example folder:
//   dotnet user-secrets set "MoreApp:CustomerId" "<customerId>"
//   dotnet user-secrets set "MoreApp:ApiKey" "<apiKey>"
// alternatively use the environment variables MoreApp__CustomerId and MoreApp__ApiKey
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();
var customerId = int.Parse(config["MoreApp:CustomerId"]
                           ?? throw new InvalidOperationException("MoreApp:CustomerId is not configured"));
var apiKey = config["MoreApp:ApiKey"]
             ?? throw new InvalidOperationException("MoreApp:ApiKey is not configured");

var service = new MoreAppService(customerId, apiKey);
var folder = await service.Builder().Folder("folderID", "My forms").BuildAsync();
var form = folder.Form("myForm1", "Form number 1");
form.AddHeader("Header 1", HeaderElementSize.H1);
var resource = await service.EnsureResourceAsync("my-test.png",
    File.ReadAllBytes(@"C:\Users\ClaasDiederichs\Downloads\Ablage-Smiley-hochkant_10x15.png"));
form.AddImage(resource);
await form.BuildAsync();