using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class CanvasElement : StyledRichTextElement
    {
        public const string ElementName = "canvas";

        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        [JsonProperty("label", NullValueHandling = NullValueHandling.Ignore)]
        public string Label { get; set; }

        [JsonProperty("hide_title", NullValueHandling = NullValueHandling.Ignore)]
        public bool? HideTitle { get; set; }

        [JsonProperty("section_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SectionId { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("is_skill_invocation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSkillInvocation { get; set; }

        public override string Type => ElementName;
    }
}
