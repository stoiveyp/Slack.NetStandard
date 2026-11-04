using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent when the context an agent view is displayed in changes (scope assistant:write, agent_view enabled).</summary>
    public class AppContextChanged : CallbackEvent
    {
        public const string EventType = "app_context_changed";

        [JsonProperty("context", NullValueHandling = NullValueHandling.Ignore)]
        public AppContext Context { get; set; }
    }

    public class AppContext
    {
        [JsonProperty("entities")]
        public IList<AppContextEntity> Entities { get; set; } = new List<AppContextEntity>();

        public bool ShouldSerializeEntities() => Entities?.Count > 0;
    }

    public class AppContextEntity
    {
        /// <summary>Entity type, e.g. "slack#/types/channel_id".</summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }

        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }
    }
}
