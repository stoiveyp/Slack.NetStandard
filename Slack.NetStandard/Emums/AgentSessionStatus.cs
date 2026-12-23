using System.Runtime.Serialization;

namespace Slack.NetStandard.Emums;

/// <summary>
/// Lifecycle status of an agent session.
/// </summary>
/// <remarks>https://docs.slack.dev/ai/agent-sessions</remarks>
public enum AgentSessionStatus
{
    /// <summary>
    /// The agent is alive and ready for the next prompt or task.
    /// </summary>
    [EnumMember(Value = "active")]
    Active,

    /// <summary>
    /// The agent is working on a user's task. A stop button is shown to the user if the app subscribes to the agent_session_stopped event.
    /// </summary>
    [EnumMember(Value = "processing")]
    Processing,

    /// <summary>
    /// The agent cannot make progress until the user intervenes, for example when the agent needs user clarification or a tool approval.
    /// </summary>
    [EnumMember(Value = "suspended")]
    Suspended,

    /// <summary>
    /// The agent has closed the session and will no longer respond on it.
    /// </summary>
    [EnumMember(Value = "closed")]
    Closed
}
