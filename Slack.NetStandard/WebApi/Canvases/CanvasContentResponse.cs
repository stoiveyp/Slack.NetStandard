using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Canvases
{
    public class CanvasContentResponse : WebApiResponse
    {
        [JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
        public string Content { get; set; }
    }
}
