using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Todos
{
    /// <summary>A to-do of the user who authorized the token. Fields that don't apply to a to-do are left out.</summary>
    public class Todo
    {
        /// <summary>Opaque id, not in the format of other Slack ids.</summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        /// <see cref="TodoStatus"/>
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("date_due", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateDue { get; set; }

        [JsonProperty("date_completed", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCompleted { get; set; }

        /// <see cref="TodoSourceType"/>
        [JsonProperty("source_type", NullValueHandling = NullValueHandling.Ignore)]
        public string SourceType { get; set; }

        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public string MessageTs { get; set; }

        [JsonProperty("permalink", NullValueHandling = NullValueHandling.Ignore)]
        public string Permalink { get; set; }
    }

    public static class TodoStatus
    {
        public const string Pending = "pending";
        public const string Completed = "completed";
        public const string Snoozed = "snoozed";
        /// <summary>Only accepted as a filter of todos.list.</summary>
        public const string All = "all";
    }

    public static class TodoSourceType
    {
        public const string Manual = "manual";
        public const string Message = "message";
        public const string File = "file";
        public const string SalesforceTask = "salesforce_task";
    }

    public static class TodoSortBy
    {
        public const string DateDue = "date_due";
        public const string DateCreated = "date_created";
    }

    /// <summary>
    /// Creates a free-text to-do (set <see cref="Title"/>) or a to-do from a message
    /// (set <see cref="ChannelId"/> and <see cref="MessageTs"/>; the title is then taken from the message).
    /// </summary>
    public class TodoCreateRequest
    {
        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        /// <summary>Unix timestamp in seconds.</summary>
        [JsonProperty("date_due", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateDue { get; set; }

        [JsonProperty("channel_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ChannelId { get; set; }

        [JsonProperty("message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public string MessageTs { get; set; }
    }

    /// <summary>Only the properties that are set are changed; at least one is required.</summary>
    public class TodoUpdateRequest
    {
        [JsonProperty("todo_id")]
        public string TodoId { get; set; }

        /// <summary>pending, completed or snoozed (snoozed also needs <see cref="DateSnoozedUntil"/>).</summary>
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }

        /// <summary>Only manual to-dos can be retitled.</summary>
        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        /// <summary>Unix timestamp in seconds; 0 clears the due date.</summary>
        [JsonProperty("date_due", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateDue { get; set; }

        /// <summary>Unix timestamp in seconds. On its own, re-snoozes an already snoozed to-do.</summary>
        [JsonProperty("date_snoozed_until", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateSnoozedUntil { get; set; }
    }

    public class TodoListRequest
    {
        /// <see cref="TodoStatus"/>
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }

        /// <see cref="TodoSortBy"/>
        [JsonProperty("sort_by", NullValueHandling = NullValueHandling.Ignore)]
        public string SortBy { get; set; }

        /// <summary>asc or desc.</summary>
        [JsonProperty("sort_direction", NullValueHandling = NullValueHandling.Ignore)]
        public string SortDirection { get; set; }

        /// <summary>1 to 50, 20 by default.</summary>
        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        /// <summary>Only valid with the status, sort_by and sort_direction it was returned for.</summary>
        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }
    }

    public class TodoResponse : WebApiResponse
    {
        [JsonProperty("todo", NullValueHandling = NullValueHandling.Ignore)]
        public Todo Todo { get; set; }
    }

    public class TodoListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        [JsonProperty("todos")]
        public IList<Todo> Todos { get; set; } = new List<Todo>();

        public bool ShouldSerializeTodos() => true;
    }
}
