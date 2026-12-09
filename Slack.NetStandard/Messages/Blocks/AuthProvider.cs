using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Slack.NetStandard.Messages.Elements;

namespace Slack.NetStandard.Messages.Blocks
{
    /// <summary>
    /// Details of a connection to an external provider (standardized app authentication).
    /// Used as the <c>primary_provider</c> of apps.user.connection.requestAuth and as the body of the <see cref="AuthProvider"/> block.
    /// </summary>
    public class AuthProviderConnection
    {
        /// <summary>Action id of the Connect button; the provider <see cref="Value"/> is sent as the action value.</summary>
        public const string ConnectActionId = "auth_provider_connect";

        /// <summary>Action id of the Disconnect button, and selected option value of Disconnect in the <see cref="Accessory"/> overflow menu.</summary>
        public const string DisconnectActionId = "auth_provider_disconnect";

        public AuthProviderConnection() { }

        public AuthProviderConnection(string value, string name, bool isConnected)
        {
            Value = value;
            Name = new PlainText(name);
            IsConnected = isConnected;
        }

        /// <summary>Unique identifier of the provider within the app, maximum 150 characters.</summary>
        [JsonProperty("value")]
        public string Value { get; set; }

        /// <summary>Plain text, maximum 75 characters.</summary>
        [JsonProperty("name")]
        public PlainText Name { get; set; }

        /// <summary>Always sent: Slack records this state for the user, so a missing value would mark them disconnected.</summary>
        [JsonProperty("is_connected")]
        public bool IsConnected { get; set; }

        /// <summary>Shown only while the user isn't connected. Plain text, maximum 150 characters.</summary>
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public PlainText Description { get; set; }

        /// <summary>HTTPS icon URL; falls back to the app's avatar.</summary>
        [JsonProperty("icon_url", NullValueHandling = NullValueHandling.Ignore)]
        public string IconUrl { get; set; }

        /// <summary>HTTPS URL opened on Connect, on a host listed in features.user_connections.auth_hosts.</summary>
        [JsonProperty("auth_url", NullValueHandling = NullValueHandling.Ignore)]
        public string AuthUrl { get; set; }

        /// <summary>HTTPS URL opened on Disconnect, on a host listed in features.user_connections.auth_hosts.</summary>
        [JsonProperty("disconnect_url", NullValueHandling = NullValueHandling.Ignore)]
        public string DisconnectUrl { get; set; }

        /// <summary>Display name of the connected account, shown when connected. Not saved by Slack: send it every time.</summary>
        [JsonProperty("connected_identity", NullValueHandling = NullValueHandling.Ignore)]
        public PlainText ConnectedIdentity { get; set; }

        /// <summary>Additional context such as an org, tenant or workspace name. Not saved by Slack: send it every time.</summary>
        [JsonProperty("connected_context", NullValueHandling = NullValueHandling.Ignore)]
        public PlainText ConnectedContext { get; set; }

        /// <summary>Overflow menu shown when connected; Slack adds Disconnect as its first option.</summary>
        [JsonProperty("accessory", NullValueHandling = NullValueHandling.Ignore)]
        public Overflow Accessory { get; set; }
    }

    /// <summary>Shows a provider's name, icon and connection state. Only supported in modals and Home tabs.</summary>
    public class AuthProvider : AuthProviderConnection, IMessageBlock
    {
        public const string MessageBlockType = "auth_provider";

        [JsonProperty("type", Order = -2)] public string Type => MessageBlockType;

        public AuthProvider() { }

        public AuthProvider(string value, string name, bool isConnected) : base(value, name, isConnected) { }

        [JsonProperty("block_id", NullValueHandling = NullValueHandling.Ignore)]
        public string BlockId { get; set; }

        /// <summary>Stable blocks rendered by clients that don't recognize auth_provider.</summary>
        [JsonProperty("fallback", NullValueHandling = NullValueHandling.Ignore)]
        public IList<IMessageBlock> Fallback { get; set; } = new List<IMessageBlock>();

        public bool ShouldSerializeFallback() => Fallback?.Any() ?? false;
    }
}
