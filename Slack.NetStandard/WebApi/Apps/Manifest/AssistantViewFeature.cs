using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Slack.NetStandard.WebApi.Assistant;

namespace Slack.NetStandard.WebApi.Apps.Manifest;

/// <summary>
/// Settings for the legacy Assistant messaging experience.
/// </summary>
/// <remarks>https://docs.slack.dev/reference/app-manifest</remarks>
[Obsolete("assistant_view is deprecated and will be removed in February 2027. Use AgentViewFeature (agent_view) instead. See https://docs.slack.dev/ai/migrating-to-agent-messaging")]
public class AssistantViewFeature
{
    [JsonProperty("assistant_description")]
    public string AssistantDescription { get; set; }

    [JsonProperty("suggested_prompts", NullValueHandling = NullValueHandling.Ignore)]
    public IList<Prompt> SuggestedPrompts { get; set; } = new List<Prompt>();

    [JsonProperty("actions", NullValueHandling = NullValueHandling.Ignore)]
    public IList<AgentViewAction> Actions { get; set; } = new List<AgentViewAction>();

    public bool ShouldSerializeSuggestedPrompts() => SuggestedPrompts?.Any() ?? false;
    public bool ShouldSerializeActions() => Actions?.Any() ?? false;
}
