using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class DateElement : StyledRichTextElement
    {
        public const string ElementName = "date";

        [JsonProperty("timestamp",NullValueHandling = NullValueHandling.Ignore)]
        public long Timestamp { get; set; }

        [JsonProperty("format", NullValueHandling = NullValueHandling.Ignore)]
        public string Format { get; set; }

        [JsonProperty("timezone", NullValueHandling = NullValueHandling.Ignore)]
        public string Timezone { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("fallback", NullValueHandling = NullValueHandling.Ignore)]
        public string Fallback { get; set; }

        public override string Type => ElementName;
    }
}