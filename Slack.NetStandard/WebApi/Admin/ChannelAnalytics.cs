using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Admin
{
    public static class ChannelAnalyticsPrivacy
    {
        public const string Public = "public";
        public const string Private = "private";
        public const string All = "all";
    }

    public abstract class ChannelAnalyticsRequest
    {
        /// <summary>Workspace to scope the results to; organization-wide when omitted with an organization-level token.</summary>
        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        /// <summary>public by default; private and all need permission to view private channel analytics.</summary>
        /// <see cref="ChannelAnalyticsPrivacy"/>
        [JsonProperty("privacy", NullValueHandling = NullValueHandling.Ignore)]
        public string Privacy { get; set; }

        /// <summary>1 to 500, 100 by default. A page can hold fewer, even none: keep paging while there is a next cursor.</summary>
        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }
    }

    public class ChannelsActivityRequest : ChannelAnalyticsRequest
    {
        /// <summary>UTC day as YYYY-MM-DD; the most recent day with data when omitted.</summary>
        [JsonProperty("date", NullValueHandling = NullValueHandling.Ignore)]
        public string Date { get; set; }

        /// <summary>Up to 500 channels; every channel when omitted.</summary>
        [JsonIgnore]
        public IList<string> ChannelIds { get; set; }

        [JsonProperty("channel_ids", NullValueHandling = NullValueHandling.Ignore)]
        private string ChannelIdList => ChannelIds?.Any() ?? false ? string.Join(",", ChannelIds) : null;
    }

    public class ChannelsMetadataRequest : ChannelAnalyticsRequest
    {
        /// <summary>Space-delimited terms matched against channel names. Maximum 256 characters.</summary>
        [JsonProperty("query", NullValueHandling = NullValueHandling.Ignore)]
        public string Query { get; set; }
    }

    public class ChannelsActivityResponse : WebApiResponse<ResponseMetadataCursor>
    {
        /// <summary>UTC day the metrics cover, as YYYY-MM-DD.</summary>
        [JsonProperty("date", NullValueHandling = NullValueHandling.Ignore)]
        public string Date { get; set; }

        [JsonProperty("available_date_range", NullValueHandling = NullValueHandling.Ignore)]
        public AnalyticsDateRange AvailableDateRange { get; set; }

        [JsonProperty("channels", NullValueHandling = NullValueHandling.Ignore)]
        public IList<ChannelActivity> Channels { get; set; } = new List<ChannelActivity>();

        public bool ShouldSerializeChannels() => Channels?.Any() ?? false;

        /// <summary>Matching channels across all pages.</summary>
        [JsonProperty("total_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalCount { get; set; }
    }

    public class AnalyticsDateRange
    {
        [JsonProperty("start_date", NullValueHandling = NullValueHandling.Ignore)]
        public string StartDate { get; set; }

        [JsonProperty("end_date", NullValueHandling = NullValueHandling.Ignore)]
        public string EndDate { get; set; }
    }

    public class ChannelActivity
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        /// <summary>Workspace that owns the channel, or an organization id for shared channels.</summary>
        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("message_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? MessageCount { get; set; }

        [JsonProperty("member_message_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? MemberMessageCount { get; set; }

        [JsonProperty("members_who_posted_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? MembersWhoPostedCount { get; set; }

        [JsonProperty("reaction_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? ReactionCount { get; set; }

        [JsonProperty("members_who_reacted_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? MembersWhoReactedCount { get; set; }

        [JsonProperty("members_who_viewed_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? MembersWhoViewedCount { get; set; }

        /// <summary>Only returned on Enterprise plans.</summary>
        [JsonProperty("huddle_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? HuddleCount { get; set; }
    }

    public class ChannelsMetadataResponse : WebApiResponse<ResponseMetadataCursor>
    {
        /// <summary>Most recent day with data, as YYYY-MM-DD: the member counts are as of that day.</summary>
        [JsonProperty("date", NullValueHandling = NullValueHandling.Ignore)]
        public string Date { get; set; }

        [JsonProperty("channels", NullValueHandling = NullValueHandling.Ignore)]
        public IList<ChannelAnalyticsMetadata> Channels { get; set; } = new List<ChannelAnalyticsMetadata>();

        public bool ShouldSerializeChannels() => Channels?.Any() ?? false;

        /// <summary>Matching channels across all pages.</summary>
        [JsonProperty("total_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalCount { get; set; }
    }

    /// <summary>Member counts are null, not 0, when the channel has no analytics data for the day.</summary>
    public class ChannelAnalyticsMetadata
    {
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }

        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("topic", NullValueHandling = NullValueHandling.Ignore)]
        public string Topic { get; set; }

        [JsonProperty("purpose", NullValueHandling = NullValueHandling.Ignore)]
        public string Purpose { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("is_private", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsPrivate { get; set; }

        [JsonProperty("is_ext_shared", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsExtShared { get; set; }

        [JsonProperty("is_org_shared", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsOrgShared { get; set; }

        [JsonProperty("total_member_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? TotalMemberCount { get; set; }

        [JsonProperty("full_member_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? FullMemberCount { get; set; }

        [JsonProperty("guest_member_count", NullValueHandling = NullValueHandling.Ignore)]
        public long? GuestMemberCount { get; set; }

        [JsonProperty("date_last_message_posted", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateLastMessagePosted { get; set; }
    }
}
