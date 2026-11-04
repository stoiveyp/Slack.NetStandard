using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Slack.NetStandard.WebApi.Functions
{
    public class FunctionCompleteSuccessRequest
    {
        [JsonProperty("function_execution_id")]
        public string FunctionExecutionId { get; set; }

        /// <summary>Object matching the output parameters of the function in the manifest.</summary>
        [JsonProperty("outputs")]
        public JObject Outputs { get; set; } = new JObject();
    }
}
