namespace MoreAppBuilder.Implementation.Client;

public partial class MoreAppResourcesClient
{
    internal MoreAppResourcesClient(HttpClient client) : this("https://api.moreapp.com/api/v1.0", client,
        jsonParser: new JsonParser(), jsonSerializer: new CustomJsonSerializer())
    {
    }
}
