using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.WebApi.Slackbot
{
    /// <summary>Window and paging of slackbot.feedback.list and slackbot.traces.list.</summary>
    public class SlackbotMetricsRequest
    {
        public SlackbotMetricsRequest() { }

        public SlackbotMetricsRequest(long since, long until)
        {
            Since = since;
            Until = until;
        }

        /// <summary>Unix seconds, included. Within the last 30 days on the first page; keep the same value on later pages.</summary>
        [JsonProperty("since")]
        public long Since { get; set; }

        /// <summary>Unix seconds, included.</summary>
        [JsonProperty("until")]
        public long Until { get; set; }

        /// <summary>Feedback: 1 to 200 items, 100 by default. Traces: 1 to 1000 spans, 500 by default.</summary>
        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }
    }

    public class SlackbotFeedbackListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        /// <summary>Newest first.</summary>
        [JsonProperty("feedback", NullValueHandling = NullValueHandling.Ignore)]
        public IList<SlackbotFeedback> Feedback { get; set; } = new List<SlackbotFeedback>();

        public bool ShouldSerializeFeedback() => Feedback?.Any() ?? false;
    }

    public class SlackbotFeedback
    {
        [JsonProperty("rating", NullValueHandling = NullValueHandling.Ignore)]
        public string Rating { get; set; }

        [JsonProperty("date_created", NullValueHandling = NullValueHandling.Ignore)]
        public long? DateCreated { get; set; }

        [JsonProperty("team_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TeamId { get; set; }

        [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UserId { get; set; }

        [JsonProperty("user_comments", NullValueHandling = NullValueHandling.Ignore)]
        public string UserComments { get; set; }

        /// <summary>Rated turn; matches the gen_ai.slack.unique_id span attribute of slackbot.traces.list.</summary>
        [JsonProperty("unique_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UniqueId { get; set; }

        /// <summary>Matches the gen_ai.conversation.id span attribute of slackbot.traces.list.</summary>
        [JsonProperty("conversation_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ConversationId { get; set; }

        /// <see cref="SlackbotFeedbackMessagesStatus"/>
        [JsonProperty("messages_status", NullValueHandling = NullValueHandling.Ignore)]
        public string MessagesStatus { get; set; }

        /// <summary>Rated conversation, empty unless <see cref="MessagesStatus"/> is shared.</summary>
        [JsonProperty("messages", NullValueHandling = NullValueHandling.Ignore)]
        public IList<SlackbotFeedbackMessage> Messages { get; set; } = new List<SlackbotFeedbackMessage>();

        public bool ShouldSerializeMessages() => Messages?.Any() ?? false;

        /// <summary>Reasons selected by the user, e.g. inaccurate_information.</summary>
        [JsonProperty("feedback_selections", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string> FeedbackSelections { get; set; } = new List<string>();

        public bool ShouldSerializeFeedbackSelections() => FeedbackSelections?.Any() ?? false;
    }

    public class SlackbotFeedbackMessage
    {
        /// <summary>user or assistant.</summary>
        [JsonProperty("role", NullValueHandling = NullValueHandling.Ignore)]
        public string Role { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }
    }

    public static class SlackbotFeedbackMessagesStatus
    {
        public const string Shared = "shared";
        public const string NotShared = "not_shared";
        public const string Unavailable = "unavailable";
    }

    public class SlackbotTracesListResponse : WebApiResponse<ResponseMetadataCursor>
    {
        /// <summary>OTLP JSON TracesData object, which can be posted as is to the /v1/traces endpoint of an OpenTelemetry collector.</summary>
        [JsonProperty("traces_data", NullValueHandling = NullValueHandling.Ignore)]
        public JObject TracesData { get; set; }
    }
}
