using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent to a manager app (Add to Slack) when one of the apps it manages is deleted.</summary>
    public class ManagedAppDeleted : CallbackEvent
    {
        public const string EventType = "managed_app_deleted";

        /// <summary>Id of the deleted managed app; the api_app_id of the envelope is the manager app.</summary>
        [JsonProperty("app_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AppId { get; set; }
    }
}
