using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class AttachmentMentionElement : StyledRichTextElement
    {
        public const string ElementName = "attachment_mention";

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppId { get; set; }

        [JsonProperty("entity_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EntityId { get; set; }

        [JsonProperty("icon_url", NullValueHandling = NullValueHandling.Ignore)]
        public string IconUrl { get; set; }

        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("ts", NullValueHandling = NullValueHandling.Ignore)]
        public string Ts { get; set; }

        [JsonProperty("full_size_preview_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FullSizePreviewEnabled { get; set; }

        [JsonProperty("icon_name", NullValueHandling = NullValueHandling.Ignore)]
        public string IconName { get; set; }

        [JsonProperty("reference_object_type", NullValueHandling = NullValueHandling.Ignore)]
        public string ReferenceObjectType { get; set; }

        [JsonProperty("product_name", NullValueHandling = NullValueHandling.Ignore)]
        public string ProductName { get; set; }

        public override string Type => ElementName;
    }
}
