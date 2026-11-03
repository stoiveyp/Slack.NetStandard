using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class WorkflowMentionElement : StyledRichTextElement
    {
        public const string ElementName = "workflow_mention";

        [JsonProperty("workflow_id", NullValueHandling = NullValueHandling.Ignore)]
        public string WorkflowId { get; set; }

        [JsonProperty("function_trigger_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FunctionTriggerId { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("ts", NullValueHandling = NullValueHandling.Ignore)]
        public string Ts { get; set; }

        public override string Type => ElementName;
    }
}
