using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_join".</summary>
    public class ChannelJoin : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_join";

        /// <summary>User who invited the joining user, only present when the user was invited.</summary>
        [JsonProperty("inviter", NullValueHandling = NullValueHandling.Ignore)]
        public string Inviter { get; set; }
    }
}
