using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements
{
    public class WorkflowObject
    {
        [JsonProperty("trigger")]
        public WorkflowTrigger Trigger { get; set; }
    }
}
