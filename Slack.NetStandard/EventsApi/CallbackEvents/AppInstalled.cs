using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent to organization-wide apps when an app is installed on a workspace of the organization.</summary>
    public class AppInstalled : CallbackEvent
    {
        public const string EventType = "app_installed";

        [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppId { get; set; }

        [JsonProperty("app_name", NullValueHandling = NullValueHandling.Ignore)]
        public string AppName { get; set; }

        [JsonProperty("app_owner_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppOwnerId { get; set; }

        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("team_domain", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamDomain { get; set; }
    }
}
