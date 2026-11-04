using Newtonsoft.Json;
using Slack.NetStandard.Objects.WorkObjects;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Sent when Slack asks the app for the comments of a work object.</summary>
    public class EntityCommentsRequested : CallbackEvent
    {
        public const string EventType = "entity_comments_requested";

        [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }

        [JsonProperty("external_ref", NullValueHandling = NullValueHandling.Ignore)]
        public ExternalRef ExternalReference { get; set; }

        [JsonProperty("entity_url", NullValueHandling = NullValueHandling.Ignore)]
        public string EntityUrl { get; set; }

        [JsonProperty("link", NullValueHandling = NullValueHandling.Ignore)]
        public Link Link { get; set; }

        /// <summary>Pagination cursor, present when a next page is requested.</summary>
        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }

        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        /// <summary>Present when the replies of a specific comment thread are requested.</summary>
        [JsonProperty("thread_root_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ThreadRootId { get; set; }

        [JsonProperty("trigger_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TriggerId { get; set; }
    }
}
