using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.EventsApi.CallbackEvents
{
    /// <summary>message event with subtype "pinned_item".</summary>
    public class PinnedItemMessage : MessageCallbackEvent
    {
        public const string MessageSubType = "pinned_item";

        /// <summary>Type of the pinned item: C (channel message), G (private group message), F (file) or Fc (file comment).</summary>
        [JsonProperty("item_type", NullValueHandling = NullValueHandling.Ignore)]
        public string ItemType { get; set; }

        [JsonProperty("item", NullValueHandling = NullValueHandling.Ignore)]
        public JObject Item { get; set; }
    }
}
