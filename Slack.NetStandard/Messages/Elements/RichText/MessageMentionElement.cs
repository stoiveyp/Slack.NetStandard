using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class MessageMentionElement : StyledRichTextElement
    {
        public const string ElementName = "message_mention";

        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public string MessageTs { get; set; }

        [JsonProperty("author_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AuthorId { get; set; }

        [JsonProperty("thread_ts", NullValueHandling = NullValueHandling.Ignore)]
        public string ThreadTs { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        public override string Type => ElementName;
    }
}
