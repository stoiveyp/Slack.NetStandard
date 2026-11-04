using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "channel_topic".</summary>
    public class ChannelTopic : MessageCallbackEvent
    {
        public const string MessageSubType = "channel_topic";

        [JsonProperty("topic", NullValueHandling = NullValueHandling.Ignore)]
        public string Topic { get; set; }
    }
}
