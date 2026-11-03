using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Slack.NetStandard.Messages.Elements
{
    public class WorkflowButton : IMessageElement
    {
        public const string ElementType = "workflow_button";

        public WorkflowButton() { }

        public WorkflowButton(string text, string actionId, WorkflowObject workflow)
        {
            Text = text;
            ActionId = actionId;
            Workflow = workflow;
        }

        [JsonProperty("type")]
        public string Type => ElementType;

        [JsonProperty("text")]
        public PlainText Text { get; set; }

        [JsonProperty("workflow")]
        public WorkflowObject Workflow { get; set; }

        [JsonProperty("action_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ActionId { get; set; }

        [JsonProperty("style", NullValueHandling = NullValueHandling.Ignore),
         JsonConverter(typeof(StringEnumConverter))]
        public ButtonStyle? Style { get; set; }

        [JsonProperty("accessibility_label", NullValueHandling = NullValueHandling.Ignore)]
        public string AccessibilityLabel { get; set; }
    }
}
