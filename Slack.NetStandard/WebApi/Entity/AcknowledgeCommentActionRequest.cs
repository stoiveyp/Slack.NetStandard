using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Entity
{
    public class AcknowledgeCommentActionRequest
    {
        /// <summary>Value from the view_submission or block_actions payload that started the comment action.</summary>
        [JsonProperty("trigger_id")]
        public string TriggerId { get; set; }

        /// <summary>Full comment data, required for edit and post actions.</summary>
        [JsonProperty("comment", NullValueHandling = NullValueHandling.Ignore)]
        public EntityComment Comment { get; set; }

        /// <summary>Set when the app failed to process the action: the mutation is then treated as not completed.</summary>
        [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }
    }
}
