using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent to organization-wide apps (scope admin.apps:read) when an app is uninstalled from a workspace.</summary>
    public class AppUninstalledTeam : CallbackEvent
    {
        public const string EventType = "app_uninstalled_team";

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
