using System.Collections.Generic;
using Newtonsoft.Json;
using Slack.NetStandard.Messages.Blocks;

namespace Slack.NetStandard.WebApi.Apps
{
    public static class UserConnectionStatus
    {
        public const string Connected = "connected";
        public const string Disconnected = "disconnected";
    }

    /// <summary>
    /// Opens (with <see cref="TriggerId"/>) or updates (with <see cref="UserId"/>) Slack's standardized authentication modal.
    /// The <see cref="AuthProviderConnection.IsConnected"/> value is saved as the user's connection status.
    /// </summary>
    public class RequestUserConnectionAuthRequest
    {
        [JsonProperty("primary_provider")]
        public AuthProviderConnection PrimaryProvider { get; set; }

        /// <summary>trigger_id of the user_connection event; opens a new modal. Call right away (about 3 seconds).</summary>
        [JsonProperty("trigger_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TriggerId { get; set; }

        /// <summary>User whose open modal is updated. Required without <see cref="TriggerId"/>, ignored with it.</summary>
        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }
    }

    /// <summary>Up to 1000 users in total across both lists.</summary>
    public class BulkUpdateUserConnectionsRequest
    {
        [JsonProperty("connected_user_ids")]
        public IList<string> ConnectedUserIds { get; set; } = new List<string>();

        [JsonProperty("disconnected_user_ids")]
        public IList<string> DisconnectedUserIds { get; set; } = new List<string>();

        public bool ShouldSerializeConnectedUserIds() => ConnectedUserIds?.Count > 0;
        public bool ShouldSerializeDisconnectedUserIds() => DisconnectedUserIds?.Count > 0;
    }

    public class BulkUpdateUserConnectionsResponse : WebApiResponse
    {
        /// <summary>Users whose status changed; users already at the requested status are left out.</summary>
        [JsonProperty("changed_user_ids")]
        public IList<string> ChangedUserIds { get; set; } = new List<string>();

        [JsonProperty("failures")]
        public IList<UserConnectionFailure> Failures { get; set; } = new List<UserConnectionFailure>();

        public bool ShouldSerializeChangedUserIds() => ChangedUserIds?.Count > 0;
        public bool ShouldSerializeFailures() => Failures?.Count > 0;
    }

    public class UserConnectionFailure
    {
        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }
    }
}
