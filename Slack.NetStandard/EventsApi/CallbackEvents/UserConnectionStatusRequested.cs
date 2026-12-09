using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>
    /// Sent when Slack has no record of whether a user is connected to the app (standardized app authentication).
    /// Answer with apps.user.connection.update or apps.user.connection.bulkUpdate.
    /// </summary>
    public class UserConnectionStatusRequested : CallbackEvent
    {
        public const string EventType = "user_connection_status_requested";

        [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }
    }
}
