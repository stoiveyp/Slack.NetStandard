using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText;

public class ColorElement : StyledRichTextElement
{
    public const string ElementName = "color";

    [JsonProperty("value",NullValueHandling = NullValueHandling.Ignore)]
    public string Value { get; set; }

    public override string Type => ElementName;
}