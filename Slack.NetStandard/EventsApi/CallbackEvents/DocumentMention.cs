using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>Describes a canvas mention (app_mention event with subtype "document_mention").</summary>
    public class DocumentMention
    {
        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        [JsonProperty("section_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SectionId { get; set; }

        [JsonProperty("mentioning_user_ids")]
        public IList<string> MentioningUserIds { get; set; } = new List<string>();

        public bool ShouldSerializeMentioningUserIds() => MentioningUserIds?.Count > 0;
    }
}
