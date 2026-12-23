using Newtonsoft.Json;
using System.Collections.Generic;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class ChannelElement : StyledRichTextElement
    {
        public const string ElementName = "channel";

        [JsonProperty("channel_id",NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("tab_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TabId { get; set; }

        [JsonProperty("from_llm", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FromLlm { get; set; }

        public override string Type => ElementName;
    }
}