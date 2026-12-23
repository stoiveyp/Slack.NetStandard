using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class Link : StyledRichTextElement
    {
        public const string ElementName = "link";

        [JsonProperty("url",NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("text",NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("unsafe", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Unsafe { get; set; }

        [JsonProperty("from_llm", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FromLlm { get; set; }

        [JsonProperty("is_slack_url", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSlackUrl { get; set; }

        [JsonProperty("truncated", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Truncated { get; set; }

        public override string Type => ElementName;
    }
}