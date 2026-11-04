using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Slack.NetStandard.Messages.Blocks;
using Slack.NetStandard.Objects.WorkObjects;

namespace Slack.NetStandard.WebApi.Entity
{
    /// <summary>Comment of a work object, as sent to entity.presentComments and entity.acknowledgeCommentAction.</summary>
    public class EntityComment
    {
        /// <summary>Unique app-side id, used when the comment is edited.</summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("sender", NullValueHandling = NullValueHandling.Ignore)]
        public EntityPayloadFieldInnerUser Sender { get; set; }

        /// <summary>Epoch seconds.</summary>
        [JsonProperty("timestamp", NullValueHandling = NullValueHandling.Ignore)]
        public long? Timestamp { get; set; }

        [JsonProperty("comment", NullValueHandling = NullValueHandling.Ignore)]
        public EntityCommentContent Comment { get; set; }

        [JsonProperty("can_edit", NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanEdit { get; set; }

        [JsonProperty("can_delete", NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanDelete { get; set; }

        [JsonProperty("can_reply", NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanReply { get; set; }

        [JsonProperty("reply_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? ReplyCount { get; set; }

        /// <summary>Up to 2 users who replied.</summary>
        [JsonProperty("reply_users")]
        public IList<EntityPayloadFieldInnerUser> ReplyUsers { get; set; } = new List<EntityPayloadFieldInnerUser>();

        public bool ShouldSerializeReplyUsers() => ReplyUsers?.Count > 0;

        [JsonProperty("latest_reply_ts", NullValueHandling = NullValueHandling.Ignore)]
        public long? LatestReplyTimestamp { get; set; }

        [JsonProperty("last_edit_ts", NullValueHandling = NullValueHandling.Ignore)]
        public long? LastEditTimestamp { get; set; }

        /// <summary>Id of the parent comment; marks this comment as a reply.</summary>
        [JsonProperty("thread_root_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ThreadRootId { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }
    }

    /// <summary>Content of a comment: either rich text <see cref="Blocks"/> or a plain/markdown <see cref="Value"/>.</summary>
    public class EntityCommentContent
    {
        [JsonProperty("blocks", NullValueHandling = NullValueHandling.Ignore)]
        public RichText Blocks { get; set; }

        [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }

        /// <summary>"markdown" to format <see cref="Value"/> as markdown.</summary>
        [JsonProperty("format", NullValueHandling = NullValueHandling.Ignore)]
        public string Format { get; set; }
    }
}
