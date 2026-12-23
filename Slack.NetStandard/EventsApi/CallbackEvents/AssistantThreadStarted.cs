using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    [Obsolete("assistant_thread_started is not sent in the Agent messaging experience (agent_view). Use AppHomeOpened with Tab == \"messages\" instead. See https://docs.slack.dev/ai/migrating-to-agent-messaging")]
    public class AssistantThreadStarted:CallbackEvent
    {
        public const string EventType = "assistant_thread_started";

        [JsonProperty("assistant_thread")]
        public AssistantThread AssistantThread { get; set; }
    }
}
