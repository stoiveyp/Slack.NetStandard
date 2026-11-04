using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.WebApi.Conversations
{
    /// <summary>Whether to upgrade or downgrade external invite permissions of a channel (conversations.externalInvitePermissions.set).</summary>
    public static class ExternalInvitePermissionAction
    {
        public const string Upgrade = "upgrade";
        public const string Downgrade = "downgrade";
    }

    public class RequestSharedInviteApproveRequest
    {
        [JsonProperty("invite_id")]
        public string InviteId { get; set; }

        /// <summary>Whether the invited team only has post-only permissions. Overrides the value of the request.</summary>
        [JsonProperty("is_external_limited", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsExternalLimited { get; set; }

        /// <summary>Channel the external user is invited to. Overrides the value of the request.</summary>
        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
        public RequestSharedInviteMessage Message { get; set; }
    }

    /// <summary>Invite text; 560 characters at most in total.</summary>
    public class RequestSharedInviteMessage
    {
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>When true <see cref="Text"/> replaces the original message, otherwise it is appended.</summary>
        [JsonProperty("is_override")]
        public bool IsOverride { get; set; }
    }

    public class RequestSharedInviteResponse : WebApiResponse
    {
        [JsonProperty("invite_id", NullValueHandling = NullValueHandling.Ignore)]
        public string InviteId { get; set; }
    }

    public class RequestSharedInviteListRequest
    {
        /// <summary>Only requests from this inviting user.</summary>
        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("include_expired", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IncludeExpired { get; set; }

        [JsonProperty("include_approved", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IncludeApproved { get; set; }

        [JsonProperty("include_denied", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IncludeDenied { get; set; }

        /// <summary>Looks up specific invitation ids (1 to 1000).</summary>
        [JsonProperty("invite_ids")]
        public IList<string> InviteIds { get; set; } = new List<string>();

        public bool ShouldSerializeInviteIds() => InviteIds?.Count > 0;

        /// <summary>1 to 1000, default 200.</summary>
        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }
    }

    public class RequestSharedInviteListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        [JsonProperty("invite_requests")]
        public IList<SharedInviteRequest> InviteRequests { get; set; } = new List<SharedInviteRequest>();

        public bool ShouldSerializeInviteRequests() => true;
    }

    /// <summary>Request to add an external user to a channel.</summary>
    public class SharedInviteRequest
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("date_last_updated", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateLastUpdated { get; set; }

        [JsonProperty("expires_at", NullValueHandling = NullValueHandling.Ignore)]
        public long? ExpiresAt { get; set; }

        [JsonProperty("date_denied", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateDenied { get; set; }

        [JsonProperty("inviting_team", NullValueHandling = NullValueHandling.Ignore)]
        public SharedChannelTeam InvitingTeam { get; set; }

        [JsonProperty("inviting_user", NullValueHandling = NullValueHandling.Ignore)]
        public User InvitingUser { get; set; }

        [JsonProperty("reviewing_user", NullValueHandling = NullValueHandling.Ignore)]
        public User ReviewingUser { get; set; }

        [JsonProperty("is_external_limited", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsExternalLimited { get; set; }

        [JsonProperty("is_sponsored", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSponsored { get; set; }

        [JsonProperty("recipient_email", NullValueHandling = NullValueHandling.Ignore)]
        public string RecipientEmail { get; set; }

        [JsonProperty("target_user", NullValueHandling = NullValueHandling.Ignore)]
        public SharedInviteTargetUser TargetUser { get; set; }

        [JsonProperty("channel", NullValueHandling = NullValueHandling.Ignore)]
        public SharedInviteChannel Channel { get; set; }
    }

    public class SharedInviteTargetUser
    {
        [JsonProperty("recipient_email", NullValueHandling = NullValueHandling.Ignore)]
        public string RecipientEmail { get; set; }

        [JsonProperty("recipient_user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string RecipientUserId { get; set; }
    }

    public class SharedInviteChannel
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("is_im", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsIm { get; set; }

        [JsonProperty("is_private", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsPrivate { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("connections")]
        public IList<SharedInviteChannelConnection> Connections { get; set; } = new List<SharedInviteChannelConnection>();

        public bool ShouldSerializeConnections() => true;

        /// <summary>Connections waiting for approval; the reference only shows empty arrays.</summary>
        [JsonProperty("pending_connections")]
        public IList<JToken> PendingConnections { get; set; } = new List<JToken>();

        public bool ShouldSerializePendingConnections() => true;

        /// <summary>The reference only shows empty arrays.</summary>
        [JsonProperty("previous_connections")]
        public IList<JToken> PreviousConnections { get; set; } = new List<JToken>();

        public bool ShouldSerializePreviousConnections() => true;
    }

    public class SharedInviteChannelConnection
    {
        [JsonProperty("team", NullValueHandling = NullValueHandling.Ignore)]
        public SharedChannelTeam Team { get; set; }

        [JsonProperty("is_private", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsPrivate { get; set; }
    }
}
