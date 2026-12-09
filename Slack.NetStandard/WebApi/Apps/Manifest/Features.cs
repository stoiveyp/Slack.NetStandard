using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Slack.NetStandard.Interaction;
using System.Linq;

namespace Slack.NetStandard.WebApi.Apps.Manifest;

public class Features
{
    [JsonProperty("app_home",NullValueHandling = NullValueHandling.Ignore)]
    public AppHomeFeature AppHome { get; set; }

    /// <summary>
    /// Settings for the Agent messaging experience. Switching an app from assistant_view to agent_view cannot be reversed.
    /// </summary>
    [JsonProperty("agent_view", NullValueHandling = NullValueHandling.Ignore)]
    public AgentViewFeature AgentView { get; set; }

    [Obsolete("assistant_view is deprecated and will be removed in February 2027. Use AgentView (agent_view) instead. See https://docs.slack.dev/ai/migrating-to-agent-messaging")]
    [JsonProperty("assistant_view", NullValueHandling = NullValueHandling.Ignore)]
    public AssistantViewFeature AssistantView { get; set; }

    [JsonProperty("bot_user",NullValueHandling = NullValueHandling.Ignore)]
    public BotUserFeature BotUser { get; set; }

    [JsonProperty("shortcuts",NullValueHandling = NullValueHandling.Ignore)]
    public IList<ShortcutFeature> Shortcuts { get; set; } = new List<ShortcutFeature>();

    [JsonProperty("slash_commands",NullValueHandling = NullValueHandling.Ignore)]
    public IList<SlackCommandFeature> SlashCommands { get; set; } = new List<SlackCommandFeature>();

    [JsonProperty("workflow_steps",NullValueHandling = NullValueHandling.Ignore)]
    public IList<WorkflowStepFeature> WorkflowSteps { get; set; } = new List<WorkflowStepFeature>();

    /// <summary>Standardized app authentication.</summary>
    [JsonProperty("user_connections", NullValueHandling = NullValueHandling.Ignore)]
    public UserConnectionsFeature UserConnections { get; set; }

    [JsonProperty("unfurl_domains", NullValueHandling = NullValueHandling.Ignore)]
    public IList<string> UnfurlDomains { get; set; } = new List<string>();

    [JsonExtensionData]
    public Dictionary<string,object> OtherFields { get; set; }

    public bool ShouldSerializeShortcuts() => Shortcuts?.Any() ?? false;
    public bool ShouldSerializeWorkflowSteps() => WorkflowSteps?.Any() ?? false;
    public bool ShouldSerializeSlashCommands() => SlashCommands?.Any() ?? false;
    public bool ShouldSerializeUnfurlDomains() => UnfurlDomains?.Any() ?? false;
}