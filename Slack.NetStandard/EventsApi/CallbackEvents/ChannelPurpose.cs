using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_purpose".</summary>
    public class ChannelPurpose : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_purpose";

        [JsonProperty("purpose", NullValueHandling = NullValueHandling.Ignore)]
        public string Purpose { get; set; }
    }
}
