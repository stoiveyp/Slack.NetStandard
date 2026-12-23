using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Slackbot
{
    public class SlackbotSkill
    {
        /// <summary>Canvas file id, or a <c>builtin:</c> reference.</summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty("category", NullValueHandling = NullValueHandling.Ignore)]
        public string Category { get; set; }

        [JsonProperty("example_prompt", NullValueHandling = NullValueHandling.Ignore)]
        public string ExamplePrompt { get; set; }

        /// <summary>Markdown body of the skill; only returned by slackbot.skills.info.</summary>
        [JsonProperty("instructions")]
        public string Instructions { get; set; }

        [JsonProperty("visibility", NullValueHandling = NullValueHandling.Ignore)]
        public string Visibility { get; set; }

        [JsonProperty("is_official", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsOfficial { get; set; }

        /// <summary>Access of the caller: e.g. owner or write.</summary>
        [JsonProperty("access", NullValueHandling = NullValueHandling.Ignore)]
        public string Access { get; set; }

        [JsonProperty("mcp_servers")]
        public IList<SlackbotSkillMcpServer> McpServers { get; set; } = new List<SlackbotSkillMcpServer>();

        public bool ShouldSerializeMcpServers() => McpServers?.Count > 0;

        [JsonProperty("usage_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? UsageCount { get; set; }

        [JsonProperty("library_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? LibraryCount { get; set; }

        [JsonProperty("creator_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatorId { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("date_updated", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateUpdated { get; set; }

        [JsonProperty("permalink", NullValueHandling = NullValueHandling.Ignore)]
        public string Permalink { get; set; }
    }

    /// <summary>App a skill needs. Declaring an app does not grant access to it.</summary>
    public class SlackbotSkillMcpServer
    {
        [JsonProperty("service_type", NullValueHandling = NullValueHandling.Ignore)]
        public string ServiceType { get; set; }

        [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppId { get; set; }

        [JsonProperty("server_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ServerId { get; set; }

        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        [JsonProperty("is_available", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsAvailable { get; set; }
    }

    public class SlackbotSkillResponse : WebApiResponse
    {
        [JsonProperty("skill", NullValueHandling = NullValueHandling.Ignore)]
        public SlackbotSkill Skill { get; set; }
    }

    public class SlackbotSkillListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        [JsonProperty("skills")]
        public IList<SlackbotSkill> Skills { get; set; } = new List<SlackbotSkill>();

        public bool ShouldSerializeSkills() => true;
    }
}
