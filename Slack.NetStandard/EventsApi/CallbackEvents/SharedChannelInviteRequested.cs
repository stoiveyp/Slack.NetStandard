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
}
