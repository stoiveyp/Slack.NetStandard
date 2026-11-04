using Newtonsoft.Json;

namespace Slack.NetStandard.WebApi.Functions
{
    public class FunctionCompleteErrorRequest
    {
        [JsonProperty("function_execution_id")]
        public string FunctionExecutionId { get; set; }

        /// <summary>Message explaining why the function failed, shown to the end user.</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
    }
}
