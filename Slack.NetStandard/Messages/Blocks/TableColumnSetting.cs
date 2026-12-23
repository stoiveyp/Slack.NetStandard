using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Blocks
{
    public static class TableColumnAlign
    {
        public const string Left = "left";
        public const string Center = "center";
        public const string Right = "right";
    }

    public class TableColumnSetting
    {
        [JsonProperty("is_wrapped", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsWrapped { get; set; }

        [JsonProperty("align", NullValueHandling = NullValueHandling.Ignore)]
        public string Align { get; set; }
    }
}