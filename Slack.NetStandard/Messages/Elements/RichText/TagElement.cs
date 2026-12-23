using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class TagElement : StyledRichTextElement
    {
        public const string ElementName = "tag";

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)]
        public string Color { get; set; }

        public override string Type => ElementName;
    }
}
