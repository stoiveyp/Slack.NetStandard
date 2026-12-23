using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Blocks
{
    public class Plan : IMessageBlock
    {
        public const string MessageBlockType = "plan";
        [JsonProperty("type")] public string Type => MessageBlockType;

        public Plan() { }

        public Plan(string title)
        {
            Title = title;
        }

        [JsonProperty("block_id", NullValueHandling = NullValueHandling.Ignore)]
        public string BlockId { get; set; }

        /// <summary>Identifier of the plan. Not documented in the Block Kit reference but sent by Block Kit Builder.</summary>
        [Experimental(ExperimentalFeatures.DiagnosticId)]
        [JsonProperty("plan_id", NullValueHandling = NullValueHandling.Ignore)]
        public string PlanId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("tasks", NullValueHandling = NullValueHandling.Ignore)]
        public IList<TaskCard> Tasks { get; set; } = new List<TaskCard>();

        public bool ShouldSerializeTasks() => Tasks?.Any() ?? false;
    }
}
