using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Slackbot
{
    /// <summary>A collection of canvas skills that people add to their library together.</summary>
    public class SlackbotSkillSet
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        /// <summary>Access of the caller: e.g. owner, write or read.</summary>
        [JsonProperty("access", NullValueHandling = NullValueHandling.Ignore)]
        public string Access { get; set; }

        [JsonProperty("is_in_library", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsInLibrary { get; set; }

        /// <summary>Includes skills the caller can't see.</summary>
        [JsonProperty("skill_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? SkillCount { get; set; }

        [JsonProperty("creator_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatorId { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("date_updated", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateUpdated { get; set; }

        [JsonProperty("permalink", NullValueHandling = NullValueHandling.Ignore)]
        public string Permalink { get; set; }
    }

    public class SlackbotSkillSetItem
    {
        [JsonProperty("skill_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SkillId { get; set; }

        /// <summary>Null when the caller can't see the skill or it is no longer available.</summary>
        [JsonProperty("skill")]
        public SlackbotSkill Skill { get; set; }
    }

    /// <summary>Values of the filter argument of slackbot.skillSets.list.</summary>
    public static class SlackbotSkillSetFilter
    {
        public const string Library = "library";
        public const string Owned = "owned";
        public const string Editable = "editable";
        public const string Accessible = "accessible";
    }

    public class SlackbotSkillSetCreateRequest
    {
        /// <summary>1 to 255 characters. Not unique.</summary>
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        /// <summary>2000 characters at most.</summary>
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
    }

    /// <summary>Only the properties that are set are changed. Send an empty description to clear it.</summary>
    public class SlackbotSkillSetUpdateRequest
    {
        [JsonProperty("skill_set_id")]
        public string SkillSetId { get; set; }

        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
    }

    public class SlackbotSkillSetListRequest
    {
        /// <see cref="SlackbotSkillSetFilter"/>
        [JsonProperty("filter", NullValueHandling = NullValueHandling.Ignore)]
        public string Filter { get; set; }

        /// <summary>next_cursor of a previous response; keep the same filter. Follow it until empty: pages can be empty.</summary>
        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }

        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }
    }

    public class SlackbotSkillSetResponse : WebApiResponse
    {
        [JsonProperty("skill_set", NullValueHandling = NullValueHandling.Ignore)]
        public SlackbotSkillSet SkillSet { get; set; }
    }

    public class SlackbotSkillSetInfoResponse : SlackbotSkillSetResponse
    {
        /// <summary>Skills in display order (not the order Slackbot runs them in).</summary>
        [JsonProperty("items")]
        public IList<SlackbotSkillSetItem> Items { get; set; } = new List<SlackbotSkillSetItem>();

        public bool ShouldSerializeItems() => true;
    }

    public class SlackbotSkillSetListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        [JsonProperty("skill_sets")]
        public IList<SlackbotSkillSet> SkillSets { get; set; } = new List<SlackbotSkillSet>();

        public bool ShouldSerializeSkillSets() => true;
    }

    /// <summary>On a failed_for_some_skills error, the skills that succeeded are kept and the others are listed in <see cref="FailedSkills"/>.</summary>
    public class SlackbotSkillSetItemsResponse : WebApiResponse
    {
        [JsonProperty("failed_skills")]
        public IList<SlackbotFailedSkill> FailedSkills { get; set; } = new List<SlackbotFailedSkill>();

        public bool ShouldSerializeFailedSkills() => FailedSkills?.Count > 0;
    }

    public class SlackbotFailedSkill
    {
        [JsonProperty("skill_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SkillId { get; set; }

        [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }
    }
}
