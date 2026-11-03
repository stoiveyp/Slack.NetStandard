using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Apps.Manifest;

public class AgentViewAction
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }
}
