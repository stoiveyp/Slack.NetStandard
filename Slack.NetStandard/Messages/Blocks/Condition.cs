using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Blocks
{
    /// <summary>
    /// Renders different blocks depending on conditions (e.g. the client used to view the message).
    /// Not documented in the Block Kit reference but available in Block Kit Builder.
    /// </summary>
    [Experimental(ExperimentalFeatures.DiagnosticId)]
    public class Condition : IMessageBlock
    {
        public const string MessageBlockType = "condition";
        [JsonProperty("type")] public string Type => MessageBlockType;

        public Condition() { }

        public Condition(params ConditionCase[] cases)
        {
            Cases = cases.ToList();
        }

        [JsonProperty("block_id", NullValueHandling = NullValueHandling.Ignore)]
        public string BlockId { get; set; }

        /// <summary>Evaluated in order; the blocks of the first matching case are rendered.</summary>
        [JsonProperty("cases")]
        public IList<ConditionCase> Cases { get; set; } = new List<ConditionCase>();

        public bool ShouldSerializeCases() => true;

        /// <summary>Blocks rendered when no case matches.</summary>
        [JsonProperty("default", NullValueHandling = NullValueHandling.Ignore)]
        public IList<IMessageBlock> Default { get; set; } = new List<IMessageBlock>();

        public bool ShouldSerializeDefault() => Default?.Any() ?? false;
    }

    [Experimental(ExperimentalFeatures.DiagnosticId)]
    public class ConditionCase
    {
        public ConditionCase() { }

        public ConditionCase(ConditionRule condition, params IMessageBlock[] blocks)
        {
            Conditions = new List<ConditionRule> { condition };
            Blocks = blocks.ToList();
        }

        [JsonProperty("conditions")]
        public IList<ConditionRule> Conditions { get; set; } = new List<ConditionRule>();

        public bool ShouldSerializeConditions() => true;

        [JsonProperty("blocks")]
        public IList<IMessageBlock> Blocks { get; set; } = new List<IMessageBlock>();

        public bool ShouldSerializeBlocks() => true;
    }

    [Experimental(ExperimentalFeatures.DiagnosticId)]
    public class ConditionRule
    {
        public const string ClientType = "client";
        public const string EqualsOperator = "=";

        public ConditionRule() { }

        public ConditionRule(string type, string op, string value)
        {
            Type = type;
            Op = op;
            Value = value;
        }

        /// <summary>Creates a rule matching the viewing client.</summary>
        public static ConditionRule Client(string value) => new ConditionRule(ClientType, EqualsOperator, value);

        /// <summary>Kind of condition, e.g. "client".</summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>Comparison operator, e.g. "=".</summary>
        [JsonProperty("op")]
        public string Op { get; set; }

        /// <summary>Value to compare to, e.g. "desktop", "ios" or "android" for the client type.</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    [Experimental(ExperimentalFeatures.DiagnosticId)]
    public static class ConditionClients
    {
        public const string Desktop = "desktop";
        public const string Ios = "ios";
        public const string Android = "android";
    }
}
