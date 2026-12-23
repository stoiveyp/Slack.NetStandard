using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.WebApi;

public class WebApiError
{
    [JsonProperty("message",NullValueHandling = NullValueHandling.Ignore)]
    public string Message { get; set; }

    [JsonProperty("pointer",NullValueHandling = NullValueHandling.Ignore)]
    public string Pointer { get; set; }

    [JsonProperty("code", NullValueHandling = NullValueHandling.Ignore)]
    public string Code { get; set; }

    /// <summary>Constraint that failed, e.g. for blocks.validate (<c>type</c>, <c>expected</c>).</summary>
    [JsonProperty("constraint", NullValueHandling = NullValueHandling.Ignore)]
    public JObject Constraint { get; set; }

    public static explicit operator WebApiError(string msg) => new (){Message=msg};
}