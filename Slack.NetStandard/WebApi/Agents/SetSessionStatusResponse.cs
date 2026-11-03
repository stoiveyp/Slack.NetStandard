using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Slack.NetStandard.Emums;

namespace Slack.NetStandard.WebApi.Agents;

public class SetSessionStatusResponse : WebApiResponse
{
    /// <summary>
    /// The session-level status, derived from the statuses of all agents in the session (suspended > processing > active > closed).
    /// </summary>
    [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore), JsonConverter(typeof(StringEnumConverter))]
    public AgentSessionStatus? Status { get; set; }

    /// <summary>
    /// The calling agent's own status, the value the call just wrote.
    /// </summary>
    [JsonProperty("agent_status", NullValueHandling = NullValueHandling.Ignore), JsonConverter(typeof(StringEnumConverter))]
    public AgentSessionStatus? AgentStatus { get; set; }

    [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
    public string Title { get; set; }
}
