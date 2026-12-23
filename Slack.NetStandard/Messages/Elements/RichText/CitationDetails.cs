using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    /// <summary>Source details of a citation. Which fields are used depends on <see cref="CitationType"/>.</summary>
    public class CitationDetails
    {
        public const string File = "file";
        public const string External = "external";
        public const string Web = "web";
        public const string Message = "message";
        public const string Memory = "memory";

        /// <summary>One of file, external, web, message or memory.</summary>
        [JsonProperty("citation_type", NullValueHandling = NullValueHandling.Ignore)]
        public string CitationType { get; set; }

        // file
        [JsonProperty("descriptor", NullValueHandling = NullValueHandling.Ignore)]
        public string Descriptor { get; set; }

        [JsonProperty("file_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FileId { get; set; }

        // external
        [JsonProperty("app_name", NullValueHandling = NullValueHandling.Ignore)]
        public string AppName { get; set; }

        [JsonProperty("app_icon_url", NullValueHandling = NullValueHandling.Ignore)]
        public string AppIconUrl { get; set; }

        // web
        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("snippet", NullValueHandling = NullValueHandling.Ignore)]
        public string Snippet { get; set; }

        // message
        [JsonProperty("channel", NullValueHandling = NullValueHandling.Ignore)]
        public string Channel { get; set; }

        [JsonProperty("message_ts", NullValueHandling = NullValueHandling.Ignore)]
        public string MessageTs { get; set; }

        // memory
        [JsonProperty("memory_id", NullValueHandling = NullValueHandling.Ignore)]
        public string MemoryId { get; set; }
    }
}
