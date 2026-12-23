using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Slackbot
{
    public class SlackbotSkillCreateRequest
    {
        /// <summary>Human-readable label, 255 characters at most. Not unique.</summary>
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        /// <summary>Markdown body of the skill. Send exactly one of <see cref="Instructions"/> or <see cref="CanvasId"/>.</summary>
        [JsonProperty("instructions", NullValueHandling = NullValueHandling.Ignore)]
        public string Instructions { get; set; }

        /// <summary>Canvas you own to convert into a skill. Send exactly one of <see cref="Instructions"/> or <see cref="CanvasId"/>.</summary>
        [JsonProperty("canvas_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CanvasId { get; set; }

        /// <summary>When Slackbot should use the skill, 400 characters at most.</summary>
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        /// <see cref="SlackbotSkillCategory"/>
        [JsonProperty("category", NullValueHandling = NullValueHandling.Ignore)]
        public string Category { get; set; }

        /// <summary>200 characters at most; may contain <c>{skill}</c>, replaced by a mention of the skill.</summary>
        [JsonProperty("example_prompt", NullValueHandling = NullValueHandling.Ignore)]
        public string ExamplePrompt { get; set; }

        [JsonProperty("mcp_servers")]
        public IList<SlackbotSkillMcpServer> McpServers { get; set; } = new List<SlackbotSkillMcpServer>();

        public bool ShouldSerializeMcpServers() => McpServers?.Count > 0;
    }

    /// <summary>Only the properties that are set are changed. Send an empty string to clear description, category or example prompt.</summary>
    public class SlackbotSkillUpdateRequest
    {
        [JsonProperty("skill_id")]
        public string SkillId { get; set; }

        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        /// <summary>Replaces the entire document.</summary>
        [JsonProperty("instructions", NullValueHandling = NullValueHandling.Ignore)]
        public string Instructions { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty("category", NullValueHandling = NullValueHandling.Ignore)]
        public string Category { get; set; }

        [JsonProperty("example_prompt", NullValueHandling = NullValueHandling.Ignore)]
        public string ExamplePrompt { get; set; }

        /// <summary>Replaces the whole list when sent. Set <see cref="ReplaceMcpServers"/> with an empty list to clear it.</summary>
        [JsonProperty("mcp_servers")]
        public IList<SlackbotSkillMcpServer> McpServers { get; set; } = new List<SlackbotSkillMcpServer>();

        /// <summary>When true, mcp_servers is sent even if empty (which clears the list).</summary>
        [JsonIgnore]
        public bool ReplaceMcpServers { get; set; }

        public bool ShouldSerializeMcpServers() => ReplaceMcpServers || McpServers?.Count > 0;
    }

    public class SlackbotSkillListRequest
    {
        /// <see cref="SlackbotSkillFilter"/>
        [JsonProperty("filter", NullValueHandling = NullValueHandling.Ignore)]
        public string Filter { get; set; }

        [JsonProperty("category", NullValueHandling = NullValueHandling.Ignore)]
        public string Category { get; set; }

        /// <summary>next_cursor of a previous response; keep the same filter and category.</summary>
        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }

        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }
    }
}
