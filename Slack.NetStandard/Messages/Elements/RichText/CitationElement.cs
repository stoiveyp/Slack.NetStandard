using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class CitationElement : StyledRichTextElement
    {
        public const string ElementName = "citation";

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("index", NullValueHandling = NullValueHandling.Ignore)]
        public int? Index { get; set; }

        [JsonProperty("details", NullValueHandling = NullValueHandling.Ignore)]
        public CitationDetails Details { get; set; }

        [JsonProperty("from_llm", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FromLlm { get; set; }

        [JsonProperty("is_slack_url", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSlackUrl { get; set; }

        public override string Type => ElementName;
    }
}
