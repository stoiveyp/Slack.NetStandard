using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.ApiCommon;
using Slack.NetStandard.JsonConverters;
using Slack.NetStandard.Objects;

namespace Slack.NetStandard.Interaction
{
    [JsonConverter(typeof(InteractionPayloadConverter))]
    public class InteractionPayload
    {
        [JsonProperty("type"),JsonConverter(typeof(StringEnumConverter))]
        public InteractionType Type { get; set; }

        [JsonProperty("user")]
        public UserSummary User { get; set; }

        [JsonProperty("team")]
        public TeamSummary Team { get; set; }

        [JsonProperty("api_app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ApiAppId { get; set; }

        [JsonProperty("token",NullValueHandling = NullValueHandling.Ignore)]
        public string Token { get; set; }

        [JsonProperty("trigger_id",NullValueHandling = NullValueHandling.Ignore)]
        public string TriggerId { get; set; }

        [JsonProperty("action_ts", NullValueHandling = NullValueHandling.Ignore)]
        public Timestamp ActionTimestamp { get; set; }

        [JsonProperty("enterprise", NullValueHandling = NullValueHandling.Ignore)]
        public SlackId Enterprise { get; set; }

        [JsonProperty("is_enterprise_install", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsEnterpriseInstall { get; set; }

        /// <summary>Token of the bot, sent when the interaction comes from a function (workflow step). Shape not detailed in the reference.</summary>
        [JsonProperty("bot_access_token", NullValueHandling = NullValueHandling.Ignore)]
        public string BotAccessToken { get; set; }

        /// <summary>Function execution data, sent when the interaction comes from a function. Shape not documented in the reference.</summary>
        [JsonProperty("function_data", NullValueHandling = NullValueHandling.Ignore)]
        public JObject FunctionData { get; set; }

        /// <summary>Interactivity context (<c>interactivity_pointer</c>, <c>interactor</c>) sent for function interactions. Shape not documented in the reference.</summary>
        [JsonProperty("interactivity", NullValueHandling = NullValueHandling.Ignore)]
        public JObject Interactivity { get; set; }

        [JsonExtensionData]
        public Dictionary<string,object> OtherFields { get; set; }
    }
}
