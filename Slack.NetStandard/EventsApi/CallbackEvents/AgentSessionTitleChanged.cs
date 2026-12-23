using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents;

/// <summary>
/// A user changed the title of an agent session.
/// </summary>
/// <remarks>https://docs.slack.dev/ai/agent-sessions#renaming-a-session</remarks>
public class AgentSessionTitleChanged : CallbackEvent
{
    public const string EventType = "agent_session_title_changed";

    [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
    public string User { get; set; }

    [JsonProperty("channel", NullValueHandling = NullValueHandling.Ignore)]
    public string Channel { get; set; }

    [JsonProperty("thread_ts", NullValueHandling = NullValueHandling.Ignore)]
    public string ThreadTimestamp { get; set; }

    [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
    public string Title { get; set; }

    /// <summary>
    /// Omitted when the session had no title before the change.
    /// </summary>
    [JsonProperty("previous_title", NullValueHandling = NullValueHandling.Ignore)]
    public string PreviousTitle { get; set; }

    [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
    public string TeamId { get; set; }

    /// <summary>
    /// Included for org-level installs.
    /// </summary>
    [JsonProperty("enterprise_id", NullValueHandling = NullValueHandling.Ignore)]
    public string EnterpriseId { get; set; }
}
