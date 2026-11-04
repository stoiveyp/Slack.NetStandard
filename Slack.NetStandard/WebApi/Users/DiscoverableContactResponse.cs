using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Users
{
    public class DiscoverableContactResponse : WebApiResponse
    {
        [JsonProperty("is_discoverable")]
        public bool IsDiscoverable { get; set; }
    }
}
