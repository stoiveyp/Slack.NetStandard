using System.Collections.Generic;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements.RichText
{
    public class UserElement : StyledRichTextElement
    {
        public const string ElementName = "user";

        [JsonProperty("user_id",NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }

        [JsonProperty("from_llm", NullValueHandling = NullValueHandling.Ignore)]
        public bool? FromLlm { get; set; }

        public override string Type => ElementName;
    }
}