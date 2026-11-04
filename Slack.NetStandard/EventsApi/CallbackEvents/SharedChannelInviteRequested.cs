using System.Collections.Generic;
using Newtonsoft.Json;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent to customers who opted in when a Slack Connect invite is requested.</summary>
    public class SharedChannelInviteRequested : CallbackEvent
    {
        public const string EventType = "shared_channel_invite_requested";

        [JsonProperty("is_external_limited", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsExternalLimited { get; set; }

        [JsonProperty("channel", NullValueHandling = NullValueHandling.Ignore)]
        public Channel Channel { get; set; }

        [JsonProperty("actor", NullValueHandling = NullValueHandling.Ignore)]
        public User Actor { get; set; }

        [JsonProperty("target_users")]
        public IList<SharedChannelInviteTarget> TargetUsers { get; set; } = new List<SharedChannelInviteTarget>();

        public bool ShouldSerializeTargetUsers() => TargetUsers?.Count > 0;

        [JsonProperty("teams_in_channel")]
        public IList<SharedChannelTeam> TeamsInChannel { get; set; } = new List<SharedChannelTeam>();

        public bool ShouldSerializeTeamsInChannel() => TeamsInChannel?.Count > 0;
    }

    public class SharedChannelInviteTarget
    {
        [JsonProperty("invite_id", NullValueHandling = NullValueHandling.Ignore)]
        public string InviteId { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }
    }

    public class SharedChannelTeam
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("avatar_base_url", NullValueHandling = NullValueHandling.Ignore)]
        public string AvatarBaseUrl { get; set; }

        [JsonProperty("domain", NullValueHandling = NullValueHandling.Ignore)]
        public string Domain { get; set; }

        [JsonProperty("icon", NullValueHandling = NullValueHandling.Ignore)]
        public SharedChannelTeamIcon Icon { get; set; }

        [JsonProperty("is_verified", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsVerified { get; set; }

        [JsonProperty("requires_sponsorship", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RequiresSponsorship { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public int? DateCreated { get; set; }
    }

    public class SharedChannelTeamIcon
    {
        [JsonProperty("image_34", NullValueHandling = NullValueHandling.Ignore)]
        public string Image34 { get; set; }

        [JsonProperty("image_default", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ImageDefault { get; set; }
    }
}
