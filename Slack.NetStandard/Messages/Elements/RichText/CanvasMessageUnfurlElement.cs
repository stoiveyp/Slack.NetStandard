using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class CanvasMessageUnfurlElement : StyledRichTextElement
    {
        public const string ElementName = "canvas_message_unfurl";

        [JsonProperty("root_message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public string RootMessageTs { get; set; }

        [JsonProperty("root_message_channel", NullValueHandling = NullValueHandling.Ignore)]
        public string RootMessageChannel { get; set; }

        public override string Type => ElementName;
    }
}
