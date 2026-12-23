using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Agents;

public class RenameSessionResponse : WebApiResponse
{
    [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
    public string Title { get; set; }
}
