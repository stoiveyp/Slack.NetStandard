using Newtonsoft.Json;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent when a user becomes or stops being a guest.</summary>
    public class UserGuestStatusChanged : CallbackEvent
    {
        public const string EventType = "user_guest_status_changed";

        [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
        public User User { get; set; }
    }
}
