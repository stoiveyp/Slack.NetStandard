using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Apps.Manifest;

public class AppHomeFeature
{
    [JsonProperty("home_tab_enabled",NullValueHandling = NullValueHandling.Ignore)]
    public bool? HomeTabEnabled { get; set; }

    [JsonProperty("messages_tab_enabled",NullValueHandling = NullValueHandling.Ignore)]
    public bool? MessagesTabEnabled { get; set; }

    [JsonProperty("messages_tab_read_only_enabled",NullValueHandling = NullValueHandling.Ignore)]
    public bool? MessagesTabReadOnlyEnabled { get; set; }

    /// <summary>
    /// Tasks tab of an agent (requires agent_view and the assistant:write scope). On by default; false turns it off for all installs and pauses existing tasks.
    /// </summary>
    [JsonProperty("agent_tasks_enabled",NullValueHandling = NullValueHandling.Ignore)]
    public bool? AgentTasksEnabled { get; set; }
}