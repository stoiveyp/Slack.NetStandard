using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Apps.Manifest;

/// <summary>Standardized app authentication. Bot events must include user_connection and user_connection_status_requested.</summary>
public class UserConnectionsFeature
{
    [JsonProperty("is_enabled")]
    public bool IsEnabled { get; set; }

    /// <summary>1 to 25 registrable domains that auth_url and disconnect_url may point to (subdomains included).</summary>
    [JsonProperty("auth_hosts")]
    public IList<string> AuthHosts { get; set; } = new List<string>();

    public bool ShouldSerializeAuthHosts() => true;
}
