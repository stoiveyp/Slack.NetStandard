using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Canvases
{
    public class CanvasContentRequest
    {
        [JsonProperty("canvas_id")]
        public string CanvasId { get; set; }

        /// <summary>"markdown" (default) or "html".</summary>
        [JsonProperty("content_type", NullValueHandling = NullValueHandling.Ignore)]
        public string ContentType { get; set; }
    }
}
