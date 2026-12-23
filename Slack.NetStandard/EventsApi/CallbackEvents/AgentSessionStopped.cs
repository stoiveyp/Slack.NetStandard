using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents;

/// <summary>
/// A user clicked the stop button on an agent session.
/// </summary>
/// <remarks>https://docs.slack.dev/reference/events/agent_session_stopped</remarks>
public class AgentSessionStopped : CallbackEvent
{
    public const string EventType = "agent_session_stopped";

    [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
    public string User { get; set; }

    [JsonProperty("channel", NullValueHandling = NullValueHandling.Ignore)]
    public string Channel { get; set; }

    [JsonProperty("thread_ts", NullValueHandling = NullValueHandling.Ignore)]
    public string ThreadTimestamp { get; set; }

    /// <summary>
    /// Timestamps of the app's in-progress streaming messages that Slack stopped in response to the click. Empty when no stream was active.
    /// </summary>
    [JsonProperty("streaming_message_ts", NullValueHandling = NullValueHandling.Ignore)]
    public IList<string> StreamingMessageTimestamps { get; set; } = new List<string>();

    public bool ShouldSerializeStreamingMessageTimestamps() => StreamingMessageTimestamps?.Any() ?? false;
}
