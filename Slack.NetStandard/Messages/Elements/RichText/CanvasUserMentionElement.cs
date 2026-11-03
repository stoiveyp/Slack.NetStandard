using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class CanvasUserMentionElement : StyledRichTextElement
    {
        public const string ElementName = "canvas_user_mention";

        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("thread_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ThreadId { get; set; }

        public override string Type => ElementName;
    }
}
