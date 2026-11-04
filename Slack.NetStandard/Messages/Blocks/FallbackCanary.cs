using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Blocks
{
    /// <summary>
    /// Block that clients not recognizing it replace with <see cref="Fallback"/>.
    /// Not documented in the Block Kit reference but available in Block Kit Builder (Reference menu).
    /// </summary>
    [Experimental(ExperimentalFeatures.DiagnosticId)]
    public class FallbackCanary : IMessageBlock
    {
        public const string MessageBlockType = "fallback_canary";
        [JsonProperty("type")] public string Type => MessageBlockType;

        public FallbackCanary() { }

        public FallbackCanary(params IMessageBlock[] fallback)
        {
            Fallback = fallback.ToList();
        }

        [JsonProperty("block_id", NullValueHandling = NullValueHandling.Ignore)]
        public string BlockId { get; set; }

        /// <summary>Blocks displayed by clients that do not recognize this block.</summary>
        [JsonProperty("fallback")]
        public IList<IMessageBlock> Fallback { get; set; } = new List<IMessageBlock>();

        public bool ShouldSerializeFallback() => true;
    }
}
