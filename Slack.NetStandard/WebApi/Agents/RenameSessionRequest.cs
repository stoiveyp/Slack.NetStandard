using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Agents;

/// <summary>
/// Renames an agent session.
/// </summary>
/// <remarks>https://docs.slack.dev/reference/methods/agents.sessions.rename</remarks>
public class RenameSessionRequest
{
    /// <summary>
    /// ID of the channel containing the agent session. Required for public channels.
    /// </summary>
    [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
    public string ChannelId { get; set; }

    /// <summary>
    /// Timestamp of the thread root message the session is scoped to. Required for thread-based sessions in regular channels and DMs. Must be omitted for session channels.
    /// </summary>
    [JsonProperty("thread_ts", NullValueHandling = NullValueHandling.Ignore)]
    public Timestamp ThreadTimestamp { get; set; }

    /// <summary>
    /// New title for the agent session (1-200 characters). For a session channel, this also renames the channel.
    /// </summary>
    [JsonProperty("title")]
    public string Title { get; set; }
}
