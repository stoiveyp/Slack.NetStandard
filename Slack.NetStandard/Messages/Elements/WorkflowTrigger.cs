using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Slack.NetStandard.Messages.Elements
{
    public class WorkflowTrigger
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("customizable_input_parameters", NullValueHandling = NullValueHandling.Ignore)]
        public IList<WorkflowInputParameter> CustomizableInputParameters { get; set; } = new List<WorkflowInputParameter>();

        public bool ShouldSerializeCustomizableInputParameters() => CustomizableInputParameters?.Any() ?? false;
    }

    public class WorkflowInputParameter
    {
        public WorkflowInputParameter() { }

        public WorkflowInputParameter(string name, string value)
        {
            Name = name;
            Value = value;
        }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
