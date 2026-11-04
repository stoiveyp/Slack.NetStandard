using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Entity
{
    public class PresentCommentsRequest
    {
        /// <summary>Comments to show the user, 100 at most.</summary>
        [JsonProperty("comments")]
        public IList<EntityComment> Comments { get; set; } = new List<EntityComment>();

        public bool ShouldSerializeComments() => true;

        [JsonProperty("trigger_id")]
        public string TriggerId { get; set; }

        /// <summary>Pagination cursor returned to the app in the next request.</summary>
        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }

        /// <summary>When false the comment composer is hidden.</summary>
        [JsonProperty("can_post_comment", NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanPostComment { get; set; }

        /// <summary>Block action id sent when a comment deletion is requested. Required when a comment has <see cref="EntityComment.CanDelete"/>.</summary>
        [JsonProperty("delete_action_id", NullValueHandling = NullValueHandling.Ignore)]
        public string DeleteActionId { get; set; }

        [JsonProperty("user_auth_required", NullValueHandling = NullValueHandling.Ignore)]
        public bool? UserAuthRequired { get; set; }

        /// <summary>Required when <see cref="UserAuthRequired"/> is true.</summary>
        [JsonProperty("user_auth_url", NullValueHandling = NullValueHandling.Ignore)]
        public string UserAuthUrl { get; set; }

        [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }
    }
}
