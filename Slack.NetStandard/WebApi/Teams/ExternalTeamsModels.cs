using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.WebApi.Teams
{
    public static class ExternalTeamConnectionStatus
    {
        public const string Connected = "CONNECTED";
        public const string Disconnected = "DISCONNECTED";
        public const string Blocked = "BLOCKED";
        public const string InReview = "IN_REVIEW";
    }

    public class ExternalTeamsListRequest
    {
        /// <summary>Items per page, default 20.</summary>
        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        /// <summary>The team_id of the last item of the previous page.</summary>
        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }

        /// <summary>team_name (default), last_active_timestamp or connection_status.</summary>
        [JsonProperty("sort_field", NullValueHandling = NullValueHandling.Ignore)]
        public string SortField { get; set; }

        /// <summary>asc (default) or desc.</summary>
        [JsonProperty("sort_direction", NullValueHandling = NullValueHandling.Ignore)]
        public string SortDirection { get; set; }

        /// <summary>Filters on Slack Connect preference overrides, e.g. approved_orgs_only, accept_sc_invites.</summary>
        [JsonProperty("slack_connect_pref_filter")]
        public IList<string> SlackConnectPrefFilter { get; set; } = new List<string>();

        public bool ShouldSerializeSlackConnectPrefFilter() => SlackConnectPrefFilter?.Count > 0;

        [JsonProperty("workspace_filter")]
        public IList<string> WorkspaceFilter { get; set; } = new List<string>();

        public bool ShouldSerializeWorkspaceFilter() => WorkspaceFilter?.Count > 0;

        /// <see cref="ExternalTeamConnectionStatus"/>
        [JsonProperty("connection_status_filter", NullValueHandling = NullValueHandling.Ignore)]
        public string ConnectionStatusFilter { get; set; }
    }

    public class ExternalTeamsListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        [JsonProperty("organizations")]
        public IList<ExternalTeamOrganization> Organizations { get; set; } = new List<ExternalTeamOrganization>();

        public bool ShouldSerializeOrganizations() => true;

        [JsonProperty("total_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalCount { get; set; }
    }

    public class ExternalTeamOrganization
    {
        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("team_name", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamName { get; set; }

        [JsonProperty("team_domain", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamDomain { get; set; }

        [JsonProperty("public_channel_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? PublicChannelCount { get; set; }

        [JsonProperty("private_channel_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? PrivateChannelCount { get; set; }

        [JsonProperty("im_channel_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? ImChannelCount { get; set; }

        [JsonProperty("mpim_channel_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? MpimChannelCount { get; set; }

        /// <summary>Shape not described precisely in the reference.</summary>
        [JsonProperty("connected_workspaces", NullValueHandling = NullValueHandling.Ignore)]
        public JToken ConnectedWorkspaces { get; set; }

        [JsonProperty("slack_connect_prefs", NullValueHandling = NullValueHandling.Ignore)]
        public JObject SlackConnectPrefs { get; set; }

        /// <see cref="ExternalTeamConnectionStatus"/>
        [JsonProperty("connection_status", NullValueHandling = NullValueHandling.Ignore)]
        public string ConnectionStatus { get; set; }

        [JsonProperty("last_active_timestamp", NullValueHandling = NullValueHandling.Ignore)]
        public long? LastActiveTimestamp { get; set; }

        [JsonProperty("is_sponsored", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSponsored { get; set; }

        [JsonProperty("canvas", NullValueHandling = NullValueHandling.Ignore)]
        public ExternalTeamOwnership Canvas { get; set; }

        [JsonProperty("lists", NullValueHandling = NullValueHandling.Ignore)]
        public ExternalTeamOwnership Lists { get; set; }
    }

    public class ExternalTeamOwnership
    {
        [JsonProperty("total_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalCount { get; set; }

        /// <summary>The reference shows objects with either team_id or count.</summary>
        [JsonProperty("ownership_details")]
        public IList<JObject> OwnershipDetails { get; set; } = new List<JObject>();

        public bool ShouldSerializeOwnershipDetails() => OwnershipDetails?.Count > 0;
    }
}
