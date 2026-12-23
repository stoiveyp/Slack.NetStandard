using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class ListRecordElement : StyledRichTextElement
    {
        public const string ElementName = "list_record";

        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        [JsonProperty("record_id", NullValueHandling = NullValueHandling.Ignore)]
        public string RecordId { get; set; }

        [JsonProperty("view_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ViewId { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        public override string Type => ElementName;
    }
}
