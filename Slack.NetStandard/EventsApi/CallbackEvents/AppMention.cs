using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    public class AppMention:CallbackEvent
    {
        public const string EventType = "app_mention";

        [JsonProperty("user",NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }

        [JsonProperty("text",NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("ts",NullValueHandling = NullValueHandling.Ignore)]
        public Timestamp Timestamp { get; set; }

        [JsonProperty("channel",NullValueHandling = NullValueHandling.Ignore)]
        public string Channel { get; set; }

        /// <summary>"document_mention" when the app was mentioned in a canvas.</summary>
        [JsonProperty("subtype", NullValueHandling = NullValueHandling.Ignore)]
        public string Subtype { get; set; }

        [JsonProperty("document_mention", NullValueHandling = NullValueHandling.Ignore)]
        public DocumentMention DocumentMention { get; set; }

        [JsonProperty("team", NullValueHandling = NullValueHandling.Ignore)]
        public string Team { get; set; }

        [JsonProperty("blocks", NullValueHandling = NullValueHandling.Ignore)]
        public System.Collections.Generic.IList<Slack.NetStandard.Messages.Blocks.IMessageBlock> Blocks { get; set; } = new System.Collections.Generic.List<Slack.NetStandard.Messages.Blocks.IMessageBlock>();

        public bool ShouldSerializeBlocks() => Blocks?.Count > 0;

        [JsonProperty("assistant_thread", NullValueHandling = NullValueHandling.Ignore)]
        public AssistantThreadToken AssistantThread { get; set; }
    }
}
