using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent when a user connects an account to or disconnects it from the app.</summary>
    public class UserConnection : CallbackEvent
    {
        public const string EventType = "user_connection";
        public const string Connect = "connect";
        public const string Disconnect = "disconnect";

        /// <summary><see cref="Connect"/> or <see cref="Disconnect"/>.</summary>
        [JsonProperty("subtype", NullValueHandling = NullValueHandling.Ignore)]
        public string Subtype { get; set; }

        [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }

        /// <summary>Only sent for <see cref="Connect"/>.</summary>
        [JsonProperty("trigger_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TriggerId { get; set; }

        /// <summary>Only sent for <see cref="Disconnect"/>.</summary>
        [JsonProperty("enterprise_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EnterpriseId { get; set; }
    }
}
