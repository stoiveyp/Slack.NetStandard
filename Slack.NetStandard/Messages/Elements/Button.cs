using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Slack.NetStandard.Messages.Elements
{
    public class Button:IMessageElement
    {
        public Button(){}

        public Button(string text, string actionId)
        {
            Text = text;
            ActionId = actionId;
        }

        [JsonProperty("type")]
        public string Type => nameof(Button).ToLower();

        [JsonProperty("text",NullValueHandling = NullValueHandling.Ignore)]
        public PlainText Text { get; set; }

        [JsonProperty("action_id",NullValueHandling = NullValueHandling.Ignore)]
        public string ActionId { get; set; }

        [JsonProperty("url",NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("value",NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }

        [JsonProperty("style",NullValueHandling = NullValueHandling.Ignore),
        JsonConverter(typeof(StringEnumConverter))]
        public ButtonStyle? Style { get; set; }

        [JsonProperty("confirm",NullValueHandling = NullValueHandling.Ignore)]
        public Confirmation Confirm { get; set; }

        [JsonProperty("accessibility_label", NullValueHandling = NullValueHandling.Ignore)]
        public string AccessibilityLabel { get; set; }

        /// <summary>Prompt sent to Slackbot when the button is clicked (max 4000 characters).</summary>
        [JsonProperty("agent_prompt", NullValueHandling = NullValueHandling.Ignore)]
        public string AgentPrompt { get; set; }

        /// <summary>Text displayed instead of <see cref="AgentPrompt"/>. Requires <see cref="AgentPrompt"/>.</summary>
        [JsonProperty("agent_prompt_display", NullValueHandling = NullValueHandling.Ignore)]
        public string AgentPromptDisplay { get; set; }

        [JsonProperty("visible_to_user_ids", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string> VisibleToUserIds { get; set; } = new List<string>();

        public bool ShouldSerializeVisibleToUserIds() => VisibleToUserIds?.Any() ?? false;
    }
}
