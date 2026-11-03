using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Blocks
{
    public class DataPoint
    {
        [JsonProperty("label")] public string Label { get; set; }
        [JsonProperty("value"), JsonConverter(typeof(Slack.NetStandard.JsonConverters.CompactNumberConverter))] public double Value { get; set; }
    }
}
