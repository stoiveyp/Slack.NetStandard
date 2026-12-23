using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Slack.NetStandard.Emums;

namespace Slack.NetStandard.WebApi.Agents;

/// <summary>
/// Sets an agent session's lifecycle status, creating the session if needed.
/// </summary>
/// <remarks>https://docs.slack.dev/reference/methods/agents.sessions.setStatus</remarks>
public class SetSessionStatusRequest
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
    /// The lifecycle status to set.
    /// </summary>
    [JsonProperty("status"), JsonConverter(typeof(StringEnumConverter))]
    public AgentSessionStatus Status { get; set; }

    /// <summary>
    /// Title for the agent session (max 200 characters). Only used when creating a new session; ignored if the session already exists.
    /// </summary>
    [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
    public string Title { get; set; }

    /// <summary>
    /// The user who initiated the session. Only used when creating a new session; ignored if the session already exists.
    /// </summary>
    [JsonProperty("initiator_user_id", NullValueHandling = NullValueHandling.Ignore)]
    public string InitiatorUserId { get; set; }

    /// <summary>
    /// Emoji to use as the agent's icon. Takes priority over icon_url. Requires the chat:write.customize scope.
    /// </summary>
    [JsonProperty("icon_emoji", NullValueHandling = NullValueHandling.Ignore)]
    public string IconEmoji { get; set; }

    /// <summary>
    /// URL to an image to use as the agent's icon. Requires the chat:write.customize scope.
    /// </summary>
    [JsonProperty("icon_url", NullValueHandling = NullValueHandling.Ignore)]
    public string IconUrl { get; set; }

    /// <summary>
    /// Display name override for the agent (max 200 characters). Requires the chat:write.customize scope.
    /// </summary>
    [JsonProperty("username", NullValueHandling = NullValueHandling.Ignore)]
    public string Username { get; set; }
}
