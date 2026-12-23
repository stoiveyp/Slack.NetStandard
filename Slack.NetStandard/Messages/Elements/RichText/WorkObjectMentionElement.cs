using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class WorkObjectMentionElement : StyledRichTextElement
    {
        public const string ElementName = "work_object_mention";

        [JsonProperty("entity_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EntityId { get; set; }

        [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppId { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("icon_url", NullValueHandling = NullValueHandling.Ignore)]
        public string IconUrl { get; set; }

        [JsonProperty("full_size_preview_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FullSizePreviewEnabled { get; set; }

        [JsonProperty("product_name", NullValueHandling = NullValueHandling.Ignore)]
        public string ProductName { get; set; }

        public override string Type => ElementName;
    }
}
